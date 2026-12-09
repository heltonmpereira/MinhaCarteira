using Xunit;

namespace MinhaCarteira.Teste.AppCliente.Base;

// Uma coleção por classe de teste: cada coleção recebe a sua própria TestFixtureAppCliente
// (com o seu próprio banco no container compartilhado) e é executada em paralelo com as demais
// pelo xUnit. Dentro de uma coleção os testes continuam rodando em sequência.

[CollectionDefinition("E2E.CrudAgendamento")]
public class ColecaoCrudAgendamentoTest : ICollectionFixture<TestFixtureAppCliente>;

[CollectionDefinition("E2E.CrudCategoriaPessoal")]
public class ColecaoCrudCategoriaPessoalTest : ICollectionFixture<TestFixtureAppCliente>;

[CollectionDefinition("E2E.CrudCentroClassificacao")]
public class ColecaoCrudCentroClassificacaoTest : ICollectionFixture<TestFixtureAppCliente>;

[CollectionDefinition("E2E.CrudContaBancaria")]
public class ColecaoCrudContaBancariaTest : ICollectionFixture<TestFixtureAppCliente>;

[CollectionDefinition("E2E.CrudDashboardMonitor")]
public class ColecaoCrudDashboardMonitorTest : ICollectionFixture<TestFixtureAppCliente>;

[CollectionDefinition("E2E.CrudMovimentoBancario")]
public class ColecaoCrudMovimentoBancarioTest : ICollectionFixture<TestFixtureAppCliente>;

[CollectionDefinition("E2E.CrudPessoa")]
public class ColecaoCrudPessoaTest : ICollectionFixture<TestFixtureAppCliente>;

[CollectionDefinition("E2E.CrudSonho")]
public class ColecaoCrudSonhoTest : ICollectionFixture<TestFixtureAppCliente>;

[CollectionDefinition("E2E.FluxoRegistroLogin")]
public class ColecaoFluxoRegistroLoginTest : ICollectionFixture<TestFixtureAppCliente>;
