namespace SimpleCodeStudio.Interpreters;

public enum TokenType
{
    Keyword, Identifier, Number, String, Operator,
    LParen, RParen, LBrace, RBrace, Semicolon, Comma,
    EOF
}

public class Token
{
    public TokenType Type { get; set; }
    public string? Value { get; set; }  
    public int Line { get; set; }
}

public class Lexer
{
    private string _source;
    private int _pos = 0;
    private int _line = 1;
    private readonly Dictionary<string, TokenType> _keywords = new()
    {
        ["var"] = TokenType.Keyword,
        ["if"] = TokenType.Keyword,
        ["else"] = TokenType.Keyword,
        ["while"] = TokenType.Keyword,
        ["fn"] = TokenType.Keyword,
        ["return"] = TokenType.Keyword,
        ["print"] = TokenType.Keyword,
        ["input"] = TokenType.Keyword,
        ["true"] = TokenType.Keyword,
        ["false"] = TokenType.Keyword
    };

    public Lexer(string source) => _source = source;

    public List<Token> Tokenize()
    {
        var tokens = new List<Token>();
        var token = NextToken();
        while (token.Type != TokenType.EOF)
        {
            tokens.Add(token);
            token = NextToken();
        }
        tokens.Add(token);
        return tokens;
    }

    private Token NextToken()
    {
        SkipWhitespace();

        if (_pos >= _source.Length)
            return new Token { Type = TokenType.EOF, Value = "", Line = _line };

        char current = _source[_pos];

        if (char.IsDigit(current))
        {
            int start = _pos;
            while (_pos < _source.Length && char.IsDigit(_source[_pos])) _pos++;
            return new Token { Type = TokenType.Number, Value = _source[start.._pos], Line = _line };
        }

        if (current == '"')
        {
            _pos++;
            int start = _pos;
            while (_pos < _source.Length && _source[_pos] != '"') _pos++;
            string value = _source[start.._pos];
            _pos++;
            return new Token { Type = TokenType.String, Value = value, Line = _line };
        }

        if (char.IsLetter(current) || current == '_')
        {
            int start = _pos;
            while (_pos < _source.Length && (char.IsLetterOrDigit(_source[_pos]) || _source[_pos] == '_')) _pos++;
            string word = _source[start.._pos];
            if (_keywords.TryGetValue(word, out var type))
                return new Token { Type = type, Value = word, Line = _line };
            return new Token { Type = TokenType.Identifier, Value = word, Line = _line };
        }

        _pos++;
        return current switch
        {
            '+' => new Token { Type = TokenType.Operator, Value = "+", Line = _line },
            '-' => new Token { Type = TokenType.Operator, Value = "-", Line = _line },
            '*' => new Token { Type = TokenType.Operator, Value = "*", Line = _line },
            '/' => new Token { Type = TokenType.Operator, Value = "/", Line = _line },
            '<' when _pos < _source.Length && _source[_pos] == '=' => new Token { Type = TokenType.Operator, Value = "<=", Line = _line },
            '>' when _pos < _source.Length && _source[_pos] == '=' => new Token { Type = TokenType.Operator, Value = ">=", Line = _line },
            '<' => new Token { Type = TokenType.Operator, Value = "<", Line = _line },
            '>' => new Token { Type = TokenType.Operator, Value = ">", Line = _line },
            '=' when _pos < _source.Length && _source[_pos] == '=' => new Token { Type = TokenType.Operator, Value = "==", Line = _line },
            '!' when _pos < _source.Length && _source[_pos] == '=' => new Token { Type = TokenType.Operator, Value = "!=", Line = _line },
            '=' => new Token { Type = TokenType.Operator, Value = "=", Line = _line },
            '(' => new Token { Type = TokenType.LParen, Value = "(", Line = _line },
            ')' => new Token { Type = TokenType.RParen, Value = ")", Line = _line },
            '{' => new Token { Type = TokenType.LBrace, Value = "{", Line = _line },
            '}' => new Token { Type = TokenType.RBrace, Value = "}", Line = _line },
            ';' => new Token { Type = TokenType.Semicolon, Value = ";", Line = _line },
            ',' => new Token { Type = TokenType.Comma, Value = ",", Line = _line },
            _ => new Token { Type = TokenType.Operator, Value = current.ToString(), Line = _line }
        };
    }

    private void SkipWhitespace()
    {
        while (_pos < _source.Length && char.IsWhiteSpace(_source[_pos]))
        {
            if (_source[_pos] == '\n') _line++;
            _pos++;
        }
    }
}