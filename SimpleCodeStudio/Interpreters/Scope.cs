namespace SimpleCodeStudio.Interpreters;

public class Scope
{
    private Dictionary<string, object> _variables = new();
    private Scope? _parent;

    public Scope(Scope? parent = null) => _parent = parent;

    public void Set(string name, object? value)
    {
        if (value == null) value = 0;
        _variables[name] = value;
    }

    public object Get(string name)
    {
        if (_variables.TryGetValue(name, out var value))
            return value;
        if (_parent != null)
            return _parent.Get(name);
        throw new Exception($"Переменная {name} не определена");
    }

    public Dictionary<string, object> GetAll()
    {
        var result = new Dictionary<string, object>(_variables);
        if (_parent != null)
            foreach (var kv in _parent.GetAll())
                if (!result.ContainsKey(kv.Key))
                    result[kv.Key] = kv.Value;
        return result;
    }
}