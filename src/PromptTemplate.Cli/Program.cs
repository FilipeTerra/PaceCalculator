using PromptTemplate;

// Pequeno programa demonstrativo do Gerenciador e Limpador de Templates de Prompts.
//
// Uso:
//   dotnet run --project src/PromptTemplate.Cli -- nome=Maria texto="  Resumo   aqui  "
//
// Cada argumento no formato chave=valor é tratado como uma variável do template.

var manager = new PromptTemplateManager();

const string template = "Olá {nome},  resuma o texto a seguir:\n\n\n{texto}";

var values = new Dictionary<string, string?>();
foreach (string arg in args)
{
    int separator = arg.IndexOf('=');
    if (separator > 0)
    {
        string key = arg[..separator];
        string value = arg[(separator + 1)..];
        values[key] = value;
    }
}

// Valores padrão para uma execução sem argumentos.
values.TryAdd("nome", "Mundo");
values.TryAdd("texto", "Este    é   um texto   com   espaços    excessivos.");

var options = new RenderOptions
{
    Sanitize = true,
    ThrowOnMissingVariable = false,
    MaxLength = 2000,
};

string resultado = manager.Render(template, values, options);

Console.WriteLine("=== Template original ===");
Console.WriteLine(template);
Console.WriteLine();
Console.WriteLine("=== Variáveis encontradas ===");
Console.WriteLine(string.Join(", ", manager.ExtractVariables(template)));
Console.WriteLine();
Console.WriteLine("=== Resultado higienizado ===");
Console.WriteLine(resultado);
