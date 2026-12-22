#!/usr/bin/env bash
# Roda a análise completa do SonarQube: begin -> build -> testes com cobertura -> end.
#
# Uso:
#   export SONAR_TOKEN=<token gerado em http://localhost:9000/account/security>
#   ./scripts/sonar-analysis.sh
#
# Variáveis opcionais:
#   SONAR_HOST_URL     (padrão: http://localhost:9000)
#   SONAR_PROJECT_KEY  (padrão: basic-school-system)
#
# Sai com código != 0 se o build, os testes ou o quality gate falharem.
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT"

: "${SONAR_TOKEN:?Defina SONAR_TOKEN com um token do SonarQube (My Account > Security).}"
SONAR_HOST_URL="${SONAR_HOST_URL:-http://localhost:9000}"
SONAR_PROJECT_KEY="${SONAR_PROJECT_KEY:-BasicSchoolSystem}"
RESULTS_DIR="$ROOT/TestResults/sonar"

if ! command -v dotnet-sonarscanner >/dev/null 2>&1; then
  echo "dotnet-sonarscanner não encontrado. Instale com: dotnet tool install --global dotnet-sonarscanner" >&2
  exit 1
fi

# Relatórios de execuções anteriores não podem entrar na análise
rm -rf "$RESULTS_DIR"

dotnet sonarscanner begin \
  /k:"$SONAR_PROJECT_KEY" \
  /n:"BasicSchoolSystem" \
  /s:"$ROOT/SonarQube.Analysis.xml" \
  /d:sonar.host.url="$SONAR_HOST_URL" \
  /d:sonar.token="$SONAR_TOKEN"

# O build precisa acontecer entre begin e end para os analisadores Roslyn rodarem
dotnet build BasicSchoolSystem.slnx --no-incremental

dotnet test BasicSchoolSystem.slnx \
  --no-build \
  --settings tests/coverlet.runsettings \
  --collect:"XPlat Code Coverage" \
  --logger "trx" \
  --results-directory "$RESULTS_DIR"

dotnet sonarscanner end /d:sonar.token="$SONAR_TOKEN"
