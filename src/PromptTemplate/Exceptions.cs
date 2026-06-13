namespace PromptTemplate;

/// <summary>Exceção base para erros de processamento de templates.</summary>
public class TemplateException : Exception
{
    public TemplateException(string message) : base(message) { }
}

/// <summary>Lançada quando uma variável do template não foi informada na entrada.</summary>
public class MissingVariableException : TemplateException
{
    /// <summary>Nome da variável que não foi encontrada.</summary>
    public string VariableName { get; }

    public MissingVariableException(string variableName)
        : base($"A variável obrigatória '{variableName}' não foi informada.")
    {
        VariableName = variableName;
    }
}

/// <summary>Lançada quando o texto final ultrapassa o limite de caracteres estipulado.</summary>
public class TemplateLengthExceededException : TemplateException
{
    /// <summary>Tamanho real do texto produzido.</summary>
    public int ActualLength { get; }

    /// <summary>Limite máximo permitido.</summary>
    public int MaxLength { get; }

    public TemplateLengthExceededException(int actualLength, int maxLength)
        : base($"O texto final possui {actualLength} caracteres, ultrapassando o limite de {maxLength}.")
    {
        ActualLength = actualLength;
        MaxLength = maxLength;
    }
}
