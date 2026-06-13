namespace PromptTemplate;

/// <summary>
/// Opções que controlam como um template é renderizado e higienizado.
/// </summary>
public class RenderOptions
{
    /// <summary>
    /// Quando <c>true</c>, lança <see cref="MissingVariableException"/> caso o template
    /// contenha uma variável que não foi informada. Quando <c>false</c> (padrão), o
    /// placeholder original (ex: <c>{nome}</c>) é mantido no texto final.
    /// </summary>
    public bool ThrowOnMissingVariable { get; set; } = false;

    /// <summary>
    /// Quando <c>true</c> (padrão), o texto resultante é higienizado: espaços duplicados
    /// e quebras de linha excessivas são reduzidos.
    /// </summary>
    public bool Sanitize { get; set; } = true;

    /// <summary>
    /// Limite máximo de caracteres do texto final. Quando definido e o resultado
    /// ultrapassa esse valor, é lançada <see cref="TemplateLengthExceededException"/>.
    /// <c>null</c> (padrão) desativa a validação de tamanho.
    /// </summary>
    public int? MaxLength { get; set; } = null;
}
