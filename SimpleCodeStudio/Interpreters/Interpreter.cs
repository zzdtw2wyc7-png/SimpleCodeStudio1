namespace SimpleCodeStudio.Interpreters;

public class Interpreter
{
    private Scope _globalScope = new();
    private Stack<string> _functionCallStack = new();
    private Dictionary<string, FunctionDefNode> _functions = new();

    public event Action<string>? OnPrint;
    public event Action<string>? OnInputRequest;
    public event Action<Dictionary<string, object>>? OnVariablesChanged;
    public event Action<Stack<string>>? OnCallStackChanged;

    public List<string> Output { get; private set; } = new();

    public object Execute(ProgramNode program)
    {
        _globalScope = new Scope();
        _functionCallStack.Clear();
        Output.Clear();

        foreach (var stmt in program.Statements)
        {
            if (stmt is FunctionDefNode func)
                _functions[func.Name] = func;
        }

        object? result = null;
        foreach (var stmt in program.Statements)
        {
            if (stmt is FunctionDefNode) continue;
            result = ExecuteNode(stmt, _globalScope);
        }
        return result!;
    }

    private object? ExecuteNode(AstNode node, Scope scope)
    {
        switch (node)
        {
            case NumberNode n: return n.Value;
            case StringNode s: return s.Value;
            case VariableNode v: return scope.Get(v.Name);
            case AssignmentNode a:
                var value = ExecuteNode(a.Expression, scope);
                scope.Set(a.VarName, value);
                OnVariablesChanged?.Invoke(scope.GetAll());
                return value;

            case BinaryOpNode b:
                var left = ExecuteNode(b.Left, scope);
                var right = ExecuteNode(b.Right, scope);
                return ApplyOperator(b.Operator, left, right);

            case IfNode ifNode:
                var cond = ExecuteNode(ifNode.Condition, scope);
                if (IsTruthy(cond))
                    return ExecuteBlock(ifNode.ThenBody, new Scope(scope));
                else if (ifNode.ElseBody != null)
                    return ExecuteBlock(ifNode.ElseBody, new Scope(scope));
                return null;

            case WhileNode whileNode:
                while (IsTruthy(ExecuteNode(whileNode.Condition, scope)))
                    ExecuteBlock(whileNode.Body, new Scope(scope));
                return null;

            case PrintNode print:
                var val = ExecuteNode(print.Expression, scope);
                var str = val?.ToString() ?? "";
                Output.Add(str);
                OnPrint?.Invoke(str);
                return null;

            case InputNode:
                // Ожидаем ввод от пользователя
                OnInputRequest?.Invoke("Введите значение:");
                // Временно возвращаем заглушку
                return 0;

            case FunctionCallNode call:
                return ExecuteFunction(call.Name, call.Arguments, scope);

            case ReturnNode ret:
                return ret.Value != null ? ExecuteNode(ret.Value, scope) : null;
        }
        return null;
    }

    private object ExecuteFunction(string name, List<AstNode> args, Scope scope)
    {
        if (!_functions.TryGetValue(name, out var func))
            throw new Exception($"Функция {name} не найдена");

        _functionCallStack.Push(name);
        OnCallStackChanged?.Invoke(_functionCallStack);

        var funcScope = new Scope(_globalScope);
        for (int i = 0; i < func.Parameters.Count; i++)
        {
            var argValue = ExecuteNode(args[i], scope);
            funcScope.Set(func.Parameters[i], argValue);
        }

        try
        {
            return ExecuteBlock(func.Body, funcScope);
        }
        finally
        {
            _functionCallStack.Pop();
            OnCallStackChanged?.Invoke(_functionCallStack);
        }
    }

    private object ExecuteBlock(List<AstNode> statements, Scope scope)
    {
        object? result = null;
        foreach (var stmt in statements)
        {
            if (stmt is ReturnNode ret)
            {
                result = ret.Value != null ? ExecuteNode(ret.Value, scope) : null;
                break;
            }
            result = ExecuteNode(stmt, scope);
        }
        return result ?? 0;
    }

    private object ApplyOperator(string op, object? left, object? right)
    {
        if (left is int l && right is int r)
        {
            return op switch
            {
                "+" => l + r,
                "-" => l - r,
                "*" => l * r,
                "/" => l / r,
                "<" => l < r ? 1 : 0,
                "<=" => l <= r ? 1 : 0,
                ">" => l > r ? 1 : 0,
                ">=" => l >= r ? 1 : 0,
                "==" => l == r ? 1 : 0,
                "!=" => l != r ? 1 : 0,
                _ => throw new Exception($"Неизвестный оператор {op}")
            };
        }
        if (left is string ls && right is string rs && op == "+")
            return ls + rs;
        throw new Exception($"Несовместимые типы для операции {op}");
    }

    private bool IsTruthy(object? value) =>
        value is int i && i != 0 ||
        value is string s && !string.IsNullOrEmpty(s) ||
        value is bool b && b;
}