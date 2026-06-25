namespace SimpleCodeStudio.Interpreters;

public class Parser
{
    private List<Token> _tokens;
    private int _pos = 0;

    public Parser(List<Token> tokens) => _tokens = tokens;

    private Token Peek(int offset = 0) =>
        _pos + offset < _tokens.Count ? _tokens[_pos + offset] : _tokens.Last();

    private Token Next() => _tokens[_pos++];

    private bool Match(TokenType type)
    {
        if (Peek().Type == type) { Next(); return true; }
        return false;
    }

    private void Expect(TokenType type)
    {
        if (!Match(type))
            throw new Exception($"Ожидался {type}, найден {Peek().Type} на строке {Peek().Line}");
    }

    public ProgramNode Parse()
    {
        var program = new ProgramNode();
        while (Peek().Type != TokenType.EOF)
            program.Statements.Add(ParseStatement());
        return program;
    }

    private AstNode ParseStatement()
    {
        var token = Peek();

        if (token.Type == TokenType.Keyword && token.Value == "fn")
            return ParseFunctionDef();

        if (token.Type == TokenType.Keyword && token.Value == "return")
            return ParseReturn();

        if (token.Type == TokenType.Keyword && token.Value == "if")
            return ParseIf();

        if (token.Type == TokenType.Keyword && token.Value == "while")
            return ParseWhile();

        if (token.Type == TokenType.Keyword && token.Value == "print")
            return ParsePrint();

        if (token.Type == TokenType.Keyword && token.Value == "var")
            return ParseAssignment();

        if (token.Type == TokenType.Identifier)
        {
            if (_pos + 1 < _tokens.Count && _tokens[_pos + 1].Type == TokenType.LParen)
                return ParseFunctionCall();
            return ParseAssignment();
        }

        if (token.Type == TokenType.Keyword && token.Value == "input")
            return new InputNode();

        throw new Exception($"Неизвестная конструкция на строке {token.Line}");
    }

    private FunctionDefNode ParseFunctionDef()
    {
        Next();
        var name = Next().Value ?? "";
        Expect(TokenType.LParen);
        var parameters = new List<string>();
        if (Peek().Type != TokenType.RParen)
        {
            parameters.Add(Next().Value ?? "");
            while (Match(TokenType.Comma))
                parameters.Add(Next().Value ?? "");
        }
        Expect(TokenType.RParen);
        Expect(TokenType.LBrace);
        var body = new List<AstNode>();
        while (Peek().Type != TokenType.RBrace)
            body.Add(ParseStatement());
        Expect(TokenType.RBrace);
        return new FunctionDefNode { Name = name, Parameters = parameters, Body = body };
    }

    private ReturnNode ParseReturn()
    {
        Next();
        var value = Peek().Type != TokenType.Semicolon ? ParseExpression() : null;
        Expect(TokenType.Semicolon);
        return new ReturnNode { Value = value };
    }

    private IfNode ParseIf()
    {
        Next();
        Expect(TokenType.LParen);
        var condition = ParseExpression();
        Expect(TokenType.RParen);
        Expect(TokenType.LBrace);
        var thenBody = new List<AstNode>();
        while (Peek().Type != TokenType.RBrace)
            thenBody.Add(ParseStatement());
        Expect(TokenType.RBrace);

        var elseBody = new List<AstNode>();
        if (Peek().Type == TokenType.Keyword && Peek().Value == "else")
        {
            Next();
            Expect(TokenType.LBrace);
            while (Peek().Type != TokenType.RBrace)
                elseBody.Add(ParseStatement());
            Expect(TokenType.RBrace);
        }
        return new IfNode { Condition = condition, ThenBody = thenBody, ElseBody = elseBody };
    }

    private WhileNode ParseWhile()
    {
        Next();
        Expect(TokenType.LParen);
        var condition = ParseExpression();
        Expect(TokenType.RParen);
        Expect(TokenType.LBrace);
        var body = new List<AstNode>();
        while (Peek().Type != TokenType.RBrace)
            body.Add(ParseStatement());
        Expect(TokenType.RBrace);
        return new WhileNode { Condition = condition, Body = body };
    }

    private PrintNode ParsePrint()
    {
        Next();
        var expr = ParseExpression();
        Expect(TokenType.Semicolon);
        return new PrintNode { Expression = expr };
    }

    private AstNode ParseAssignment()
    {
        var varName = Next().Value ?? "";
        Expect(TokenType.Operator);
        var value = ParseExpression();
        Expect(TokenType.Semicolon);
        return new AssignmentNode { VarName = varName, Expression = value };
    }

    private FunctionCallNode ParseFunctionCall()
    {
        var name = Next().Value ?? "";
        Expect(TokenType.LParen);
        var args = new List<AstNode>();
        if (Peek().Type != TokenType.RParen)
        {
            args.Add(ParseExpression());
            while (Match(TokenType.Comma))
                args.Add(ParseExpression());
        }
        Expect(TokenType.RParen);
        Expect(TokenType.Semicolon);
        return new FunctionCallNode { Name = name, Arguments = args };
    }

    private AstNode ParseExpression()
    {
        var left = ParseTerm();
        while (Peek().Type == TokenType.Operator &&
               (Peek().Value == "+" || Peek().Value == "-" ||
                Peek().Value == "<" || Peek().Value == "<=" ||
                Peek().Value == ">" || Peek().Value == ">=" ||
                Peek().Value == "==" || Peek().Value == "!="))
        {
            var op = Next().Value ?? "";
            var right = ParseTerm();
            left = new BinaryOpNode { Operator = op, Left = left, Right = right };
        }
        return left;
    }

    private AstNode ParseTerm()
    {
        var left = ParseFactor();
        while (Peek().Type == TokenType.Operator && (Peek().Value == "*" || Peek().Value == "/"))
        {
            var op = Next().Value ?? "";
            var right = ParseFactor();
            left = new BinaryOpNode { Operator = op, Left = left, Right = right };
        }
        return left;
    }

    private AstNode ParseFactor()
    {
        var token = Peek();

        if (token.Type == TokenType.Number)
        {
            Next();
            return new NumberNode(int.Parse(token.Value ?? "0"));
        }

        if (token.Type == TokenType.String)
        {
            Next();
            return new StringNode(token.Value ?? "");
        }

        if (token.Type == TokenType.Identifier)
        {
            if (_pos + 1 < _tokens.Count && _tokens[_pos + 1].Type == TokenType.LParen)
                return ParseFunctionCall();
            Next();
            return new VariableNode(token.Value ?? "");
        }

        if (token.Type == TokenType.Keyword && token.Value == "input")
        {
            Next();
            Expect(TokenType.LParen);
            Expect(TokenType.RParen);
            return new InputNode();
        }

        if (token.Type == TokenType.Keyword && (token.Value == "true" || token.Value == "false"))
        {
            Next();
            return new NumberNode(token.Value == "true" ? 1 : 0);
        }

        if (token.Type == TokenType.LParen)
        {
            Next();
            var expr = ParseExpression();
            Expect(TokenType.RParen);
            return expr;
        }

        throw new Exception($"Неожиданный токен: {token.Value} на строке {token.Line}");
    }
}