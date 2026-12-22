# Testing Guide

## Scope

This project uses **unit tests only**.

| Layer | Unit tests |
| --- | --- |
| **Domain** | Yes |
| **Application** | Yes |
| **Infrastructure** | Never |

Write unit tests for Entities, Services, UseCases and Mappers.

## Patterns

- Always write unit tests for each Domain method.
- Always create one test file per Domain method.
- Always add a tag to each `TestCase` and `TestSuite` identifying the Domain method.
- Always follow the AAA pattern (Arrange, Act, Assert) in each test.
- Always follow the FIRST principles (Fast, Isolated, Repeatable, Self-validating, Timely).

## Test Techniques

- **Boundary value analysis:** targets the edges of ranges (min, just below/above min, max, just below/above max), where off-by-one bugs hide.
- **Equivalence partitioning:** splits inputs into valid and invalid classes, so one representative value covers a range.

## Test Smells

Avoid the smells below. If an existing test has any of them, list it and suggest a refactor.

> The examples show what **not** to do.

### Mystery Guest

The test depends on external data that is not visible in the test itself.

```csharp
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

### Eager Test

A single test verifies several behaviors at once.

```csharp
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

### Assertion Roulette

Many assertions without messages make it hard to tell which rule failed.

```csharp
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

### Lazy Test

Several tests repeat the same logic, changing only the input values.

```csharp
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

### Sleepy Test

The test waits for real time to pass.

```csharp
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
