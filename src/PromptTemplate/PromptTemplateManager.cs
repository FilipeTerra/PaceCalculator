using System.Text.RegularExpressions;

namespace PromptTemplate;

/// <summary>
/// Gerenciador e limpador de templates de prompts.
/// Recebe um texto base com variáveis no formato <c>{nome}</c>, substitui pelos valores
/// informados e higieniza a string resultante.
/// </summary>
public partial class PromptTemplateManager
{
    // Variáveis no formato {nome}. Aceita letras, dígitos e underscore.
    [GeneratedRegex(@"\{(\w+)\}", RegexOptions.Compiled)]
    private static partial Regex VariablePattern();

    // Sequências de 3+ quebras de linha (mantém no máximo uma linha em branco).
    [GeneratedRegex(@"\n{3,}", RegexOptions.Compiled)]
    private static partial Regex ExcessiveNewlines();

    // Dois ou mais espaços/tabs consecutivos.
    [GeneratedRegex(@"[ \t]{2,}", RegexOptions.Compiled)]
    private static partial Regex RepeatedSpaces();

    // Espaços/tabs antes de uma quebra de linha (espaços no fim da linha).
    [GeneratedRegex(@"[ \t]+\n", RegexOptions.Compiled)]
    private static partial Regex TrailingLineSpaces();

    /// <summary>
    /// Renderiza um template substituindo as variáveis pelos valores informados e,
    /// opcionalmente, higienizando e validando o resultado.
    /// </summary>
    /// <param name="template">Texto base com variáveis no formato <c>{nome}</c>.</param>
    /// <param name="values">Dicionário de valores. Pode ser <c>null</c>.</param>
    /// <param name="options">Opções de renderização. Se <c>null</c>, usa os padrões.</param>
    /// <returns>O texto final processado. Retorna string vazia para template nulo ou vazio.</returns>
    /// <exception cref="MissingVariableException">
    /// Quando <see cref="RenderOptions.ThrowOnMissingVariable"/> é <c>true</c> e falta uma variável.
    /// </exception>
    /// <exception cref="TemplateLengthExceededException">
    /// Quando o resultado ultrapassa <see cref="RenderOptions.MaxLength"/>.
    /// </exception>
    public string Render(
        string? template,
        IDictionary<string, string?>? values = null,
        RenderOptions? options = null)
    {
        options ??= new RenderOptions();

        // Entradas nulas/vazias não devem quebrar a execução.
        if (string.IsNullOrEmpty(template))
        {
            return string.Empty;
        }

        values ??= new Dictionary<string, string?>();

        string result = VariablePattern().Replace(template, match =>
        {
            string key = match.Groups[1].Value;

            if (values.TryGetValue(key, out string? value) && value is not null)
            {
                return value;
            }

            if (options.ThrowOnMissingVariable)
            {
                throw new MissingVariableException(key);
            }

            // Mantém o placeholder original quando a variável não foi informada.
            return match.Value;
        });

        if (options.Sanitize)
        {
            result = Sanitize(result);
        }

        if (options.MaxLength is int max && result.Length > max)
        {
            throw new TemplateLengthExceededException(result.Length, max);
        }

        return result;
    }

    /// <summary>
    /// Higieniza um texto: normaliza quebras de linha, remove espaços duplicados,
    /// colapsa quebras de linha excessivas e remove espaços nas extremidades.
    /// </summary>
    /// <param name="text">Texto a ser higienizado. Pode ser <c>null</c>.</param>
    /// <returns>O texto higienizado, ou string vazia para entrada nula/vazia.</returns>
    public string Sanitize(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        // Normaliza terminadores de linha (Windows/Mac antigo) para '\n'.
        text = text.Replace("\r\n", "\n").Replace("\r", "\n");

        // Remove espaços/tabs no fim de cada linha.
        text = TrailingLineSpaces().Replace(text, "\n");

        // Colapsa 3+ quebras de linha em no máximo uma linha em branco.
        text = ExcessiveNewlines().Replace(text, "\n\n");

        // Colapsa espaços/tabs duplicados em um único espaço.
        text = RepeatedSpaces().Replace(text, " ");

        // Remove espaços e quebras de linha das extremidades.
        return text.Trim();
    }

    /// <summary>
    /// Extrai os nomes das variáveis presentes em um template, sem repetições.
    /// </summary>
    public IReadOnlyCollection<string> ExtractVariables(string? template)
    {
        if (string.IsNullOrEmpty(template))
        {
            return Array.Empty<string>();
        }

        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (Match match in VariablePattern().Matches(template))
        {
            names.Add(match.Groups[1].Value);
        }

        return names;
    }
}
