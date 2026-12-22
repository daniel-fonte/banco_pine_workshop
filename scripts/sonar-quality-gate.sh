#!/usr/bin/env bash
# Cria o projeto (se ainda não existir) e cria (ou recria) o quality gate "BasicSchoolSystem",
# associando-o ao projeto. Rode antes da primeira análise.
# Idempotente: se o gate já existir, as condições são apagadas e recriadas a partir
# da lista abaixo, que é a fonte da verdade.
#
# Uso (token de um usuário com "Administer Quality Gates" e "Create Projects", ex.: admin):
#   export SONAR_TOKEN=<token de um usuário admin>
#   ./scripts/sonar-quality-gate.sh
#
# Variáveis opcionais: SONAR_HOST_URL, SONAR_PROJECT_KEY (mesmos padrões de sonar-analysis.sh)
set -euo pipefail

: "${SONAR_TOKEN:?Defina SONAR_TOKEN com um token de administrador do SonarQube.}"
SONAR_HOST_URL="${SONAR_HOST_URL:-http://localhost:9000}"
SONAR_PROJECT_KEY="${SONAR_PROJECT_KEY:-basic-school-system}"
SONAR_PROJECT_NAME="BasicSchoolSystem"
GATE_NAME="BasicSchoolSystem"

# Condições: "métrica operador limite". A condição reprova o gate quando
# <valor> <operador> <limite> (LT = menor que, GT = maior que).
CONDITIONS=(
  # --- Código novo (Clean as You Code) ---
  "new_violations                 GT 0"    # nenhuma issue nova
  "new_security_hotspots_reviewed LT 100"  # todo hotspot novo revisado
  "new_coverage                   LT 80"   # cobertura de linhas do código novo >= 80%
  "new_branch_coverage            LT 80"   # cobertura de branches do código novo >= 80%
  "new_duplicated_lines_density   GT 3"    # duplicação no código novo <= 3%
  # --- Código geral ---
  "coverage                       LT 80"   # cobertura total do core >= 80% 
  "branch_coverage                LT 75"   # cobertura total de branches >= 75% 
  "duplicated_lines_density       GT 3"    # duplicação total <= 3%
)

api() {
  # api <GET|POST> <endpoint> [campo=valor ...]
  local method="$1" endpoint="$2"; shift 2
  local args=()
  for kv in "$@"; do args+=(--data-urlencode "$kv"); done
  if [[ "$method" == GET ]]; then args=(-G "${args[@]}"); fi
  local body code
  body=$(curl -sS -u "$SONAR_TOKEN:" -X "$method" -w $'\n%{http_code}' "$SONAR_HOST_URL/api/$endpoint" "${args[@]}")
  code="${body##*$'\n'}"; body="${body%$'\n'*}"
  if [[ "$code" != 2* ]]; then
    # Mostra a mensagem do SonarQube, ex.: {"errors":[{"msg":"..."}]}
    echo "  ERRO HTTP $code em $method /api/$endpoint: $body" >&2
    return 1
  fi
  printf '%s' "$body"
}

json() {
  # json '<expressão python sobre d>'  (lê JSON do stdin)
  python3 -c "import json,sys; d=json.load(sys.stdin); print($1)"
}

echo "SonarQube em $SONAR_HOST_URL"

status=$(curl -sS "$SONAR_HOST_URL/api/system/status" | json "d['status']")
if [[ "$status" != UP ]]; then
  echo "Servidor ainda não está pronto (status: $status). Aguarde e rode de novo." >&2
  exit 1
fi

if [[ "$(api GET projects/search "projects=$SONAR_PROJECT_KEY" | json "len(d['components'])")" == 0 ]]; then
  echo "- criando projeto $SONAR_PROJECT_KEY"
  api POST projects/create "project=$SONAR_PROJECT_KEY" "name=$SONAR_PROJECT_NAME" "mainBranch=main" >/dev/null
else
  echo "- projeto $SONAR_PROJECT_KEY já existe"
fi

echo "Quality gate '$GATE_NAME'"

if api GET qualitygates/show "name=$GATE_NAME" >/dev/null 2>&1; then
  echo "- já existe"
else
  echo "- criando"
  api POST qualitygates/create "name=$GATE_NAME" >/dev/null
fi

# Sempre limpa as condições: além das de execuções anteriores, o SonarQube (10+) já cria
# o gate com condições padrão, e adicionar uma métrica repetida dá HTTP 400.
echo "- removendo condições existentes"
for id in $(api GET qualitygates/show "name=$GATE_NAME" | json "' '.join(str(c['id']) for c in d.get('conditions', []))"); do
  api POST qualitygates/delete_condition "id=$id" >/dev/null
done

for cond in "${CONDITIONS[@]}"; do
  read -r metric op error <<<"$cond"
  echo "- condição: $metric $op $error"
  api POST qualitygates/create_condition \
    "gateName=$GATE_NAME" "metric=$metric" "op=$op" "error=$error" >/dev/null
done

echo "- associando ao projeto $SONAR_PROJECT_KEY"
api POST qualitygates/select "gateName=$GATE_NAME" "projectKey=$SONAR_PROJECT_KEY" >/dev/null

echo "Pronto. Confira em $SONAR_HOST_URL/quality_gates"
