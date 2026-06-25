namespace SimpleCodeStudio.Interpreters;

public abstract class AstNode { }

public class ProgramNode : AstNode
{
    public List<AstNode> Statements { get; set; } = new();
}

public class NumberNode : AstNode
{
    public int Value { get; set; }
    public NumberNode(int value) => Value = value;
}

public class StringNode : AstNode
{
    public string Value { get; set; }
    public StringNode(string value) => Value = value;
}

public class VariableNode : AstNode
{
    public string Name { get; set; }
    public VariableNode(string name) => Name = name;
}

public class AssignmentNode : AstNode
{
    public string VarName { get; set; } = string.Empty;
    public AstNode Expression { get; set; } = null!;
}

public class IfNode : AstNode
{
    public AstNode Condition { get; set; } = null!;
    public List<AstNode> ThenBody { get; set; } = new();
    public List<AstNode>? ElseBody { get; set; }
}

public class WhileNode : AstNode
{
    public AstNode Condition { get; set; } = null!;
    public List<AstNode> Body { get; set; } = new();
}

public class FunctionDefNode : AstNode
{
    public string Name { get; set; } = string.Empty;
    public List<string> Parameters { get; set; } = new();
    public List<AstNode> Body { get; set; } = new();
}

public class FunctionCallNode : AstNode
{
    public string Name { get; set; } = string.Empty;
    public List<AstNode> Arguments { get; set; } = new();
}

public class ReturnNode : AstNode
{
    public AstNode? Value { get; set; }
}

public class BinaryOpNode : AstNode
{
    public string Operator { get; set; } = string.Empty;
    public AstNode Left { get; set; } = null!;
    public AstNode Right { get; set; } = null!;
}

public class InputNode : AstNode { }

public class PrintNode : AstNode
{
    public AstNode Expression { get; set; } = null!;
}