using PromptTemplate;
using Xunit;

namespace PromptTemplate.Tests;

public class PromptTemplateManagerTests
{
    private readonly PromptTemplateManager _manager = new();

    // 1) Substituir múltiplas variáveis na mesma string com sucesso.
    [Fact]
    public void Render_ComMultiplasVariaveis_SubstituiTodas()
    {
        const string template = "Olá {nome}, resuma o texto: {texto}";
        var values = new Dictionary<string, string?>
        {
            ["nome"] = "Maria",
            ["texto"] = "Engenharia de Software",
        };

        string resultado = _manager.Render(template, values);

        Assert.Equal("Olá Maria, resuma o texto: Engenharia de Software", resultado);
    }

    // 2a) Por padrão, mantém o placeholder quando falta uma variável.
    [Fact]
    public void Render_VariavelFaltando_MantemPlaceholderPorPadrao()
    {
        const string template = "Olá {nome}, bem-vindo ao {lugar}";
        var values = new Dictionary<string, string?> { ["nome"] = "João" };

        string resultado = _manager.Render(template, values);

        Assert.Equal("Olá João, bem-vindo ao {lugar}", resultado);
    }

    // 2b) Com a opção ativada, lança erro quando falta uma variável.
    [Fact]
    public void Render_VariavelFaltando_LancaExcecaoQuandoConfigurado()
    {
        const string template = "Olá {nome}, bem-vindo ao {lugar}";
        var values = new Dictionary<string, string?> { ["nome"] = "João" };
        var options = new RenderOptions { ThrowOnMissingVariable = true };

        var ex = Assert.Throws<MissingVariableException>(
            () => _manager.Render(template, values, options));

        Assert.Equal("lugar", ex.VariableName);
    }

    // 3) Remover espaços duplos e quebras de linha excessivas do texto final.
    [Fact]
    public void Render_ComEspacosEQuebrasExcessivas_HigienizaTexto()
    {
        const string template = "Olá   {nome},\n\n\n\nresuma   isto:   {texto}   ";
        var values = new Dictionary<string, string?>
        {
            ["nome"] = "Ana",
            ["texto"] = "ok",
        };

        string resultado = _manager.Render(template, values);

        Assert.Equal("Olá Ana,\n\nresuma isto: ok", resultado);
    }

    [Fact]
    public void Sanitize_NormalizaQuebrasDeLinhaWindows()
    {
        string resultado = _manager.Sanitize("linha1\r\n\r\n\r\n\r\nlinha2");

        Assert.Equal("linha1\n\nlinha2", resultado);
    }

    // 4) Tratar entradas nulas ou completamente vazias sem quebrar a execução.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Render_TemplateNuloOuVazio_RetornaStringVazia(string? template)
    {
        string resultado = _manager.Render(template, null);

        Assert.Equal(string.Empty, resultado);
    }

    [Fact]
    public void Render_ValuesNulo_MantemPlaceholdersSemQuebrar()
    {
        const string template = "Olá {nome}";

        string resultado = _manager.Render(template, values: null);

        Assert.Equal("Olá {nome}", resultado);
    }

    [Fact]
    public void Render_ValorNuloNoDicionario_TratadoComoAusente()
    {
        const string template = "Olá {nome}";
        var values = new Dictionary<string, string?> { ["nome"] = null };

        string resultado = _manager.Render(template, values);

        Assert.Equal("Olá {nome}", resultado);
    }

    // 5) Validar se a string final ultrapassa um limite estipulado de caracteres.
    [Fact]
    public void Render_ResultadoUltrapassaLimite_LancaExcecao()
    {
        const string template = "{texto}";
        var values = new Dictionary<string, string?>
        {
            ["texto"] = new string('a', 50),
        };
        var options = new RenderOptions { MaxLength = 10 };

        var ex = Assert.Throws<TemplateLengthExceededException>(
            () => _manager.Render(template, values, options));

        Assert.Equal(50, ex.ActualLength);
        Assert.Equal(10, ex.MaxLength);
    }

    [Fact]
    public void Render_ResultadoDentroDoLimite_NaoLancaExcecao()
    {
        const string template = "{texto}";
        var values = new Dictionary<string, string?> { ["texto"] = "curto" };
        var options = new RenderOptions { MaxLength = 10 };

        string resultado = _manager.Render(template, values, options);

        Assert.Equal("curto", resultado);
    }

    // Extras de apoio.
    [Fact]
    public void ExtractVariables_RetornaNomesSemRepeticao()
    {
        const string template = "{a} {b} {a} {c}";

        var variaveis = _manager.ExtractVariables(template);

        Assert.Equal(3, variaveis.Count);
        Assert.Contains("a", variaveis);
        Assert.Contains("b", variaveis);
        Assert.Contains("c", variaveis);
    }

    [Fact]
    public void Render_SanitizeDesativado_PreservaEspacos()
    {
        const string template = "Olá   {nome}";
        var values = new Dictionary<string, string?> { ["nome"] = "Bia" };
        var options = new RenderOptions { Sanitize = false };

        string resultado = _manager.Render(template, values, options);

        Assert.Equal("Olá   Bia", resultado);
    }
}
