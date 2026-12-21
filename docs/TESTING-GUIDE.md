# PATTERNS

- Always implements unit test to each Domain method
- Always include a tag to each TestCase and TestSuite to represent Domain method
- Always create a file to each Domain method
- Always follow AAA pattern to each test
- Always follow FIRST principles

# RULES

- Never implements testes to Infrastructure layer
- Implements Unit Testing only Application and Domain layer

# TESTS SMELS

Avoid these test smells on tests:

## MYSTERY GUEST
```
[Test]
public void Importar_ArquivoDePosts_CriaTodos()
{
    // Problema: de onde vêm esses dados?
    var json = File.ReadAllText("dados/posts.json");
    var sut = new PostImporter();
 
    var result = sut.Importar(json);
 
    // Por que 3? Só quem abrir o arquivo sabe
    Assert.That(result.Count, Is.EqualTo(3));
}
```

## EAGER TEST
```
[Test]
public async Task PostService_FuncionaCorretamente()
{
    var repo = new Mock<IPostRepository>();
    repo.Setup(r => r.UserExistsAsync(189)).ReturnsAsync(true);
    var sut = new PostService(repo.Object);
 
    // Problema: criar, editar e excluir no mesmo teste
    var post = await sut.CreateAsync(new("A", "Texto", 189));
    Assert.That(post.Title, Is.EqualTo("A"));
 
    await sut.UpdateAsync(post.Id, new("B", "Texto"));
    Assert.That((await sut.GetAsync(post.Id)).Title, Is.EqualTo("B"));
 
    await sut.DeleteAsync(post.Id);
    Assert.That(await sut.GetAsync(post.Id), Is.Null);
}
```

## ASSERTION ROULETTE
```
[Test]
public void Calcular_ClienteVip_AplicaRegras()
{
    var pedido = new Pedido(total: 250m, clienteVip: true);
 
    var result = new CalculadoraPedido().Calcular(pedido);
 
    // Problema: falhou... mas qual regra?
    Assert.That(result.Frete, Is.EqualTo(0m));
    Assert.That(result.Desconto, Is.EqualTo(25m));
    Assert.That(result.Total, Is.EqualTo(225m));
    Assert.That(result.Pontos, Is.EqualTo(22));
    Assert.That(result.Status, Is.EqualTo("Aprovado"));
}
```

## LAZY TEST
```
[Test]
public void CalcularFrete_Total50_Retorna15()
{
    var sut = new FreteCalculator();
    Assert.That(sut.CalcularFrete(50m), Is.EqualTo(15m));
}
 
[Test]
public void CalcularFrete_Total100_Retorna15()
{
    var sut = new FreteCalculator();
    Assert.That(sut.CalcularFrete(100m), Is.EqualTo(15m));
}
 
// Problema: mais cópias para 120, 150... e o limite 200?

```

## SLEEPY TEST
```
[Test]
public void Agendar_PostParaDaquiDoisSegundos_Publica()
{
    var post = new Post("Unit Tests", "NUnit", 189);
    var sut = new AgendadorDePosts();
 
    sut.Agendar(post, TimeSpan.FromSeconds(2));
 
    // Problema: espera real para o tempo passar
    Thread.Sleep(3000);
 
    Assert.That(post.Status, Is.EqualTo(PostStatus.Publicado));
}
```

If exists test with some of these Test Smells, list and suggest refactor




