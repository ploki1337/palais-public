namespace palais.Menu.UI;

public class AnimationController
{
    private readonly Dictionary<string, float> _values = new Dictionary<string, float>();

    public float Lerp(string id, float target, float speed, float deltaTime)
    {
        if (!_values.TryGetValue(id, out float current))
        {
            current = target;
            _values[id] = current;
        }

        float delta = (target - current) * (speed * deltaTime);

        if (Math.Abs(target - current) < 0.005f)
            current = target;
        else
            current += delta;

        _values[id] = current;
        return current;
    }

    public void Set(string id, float value) => _values[id] = value;
    public float Get(string id) => _values.TryGetValue(id, out float val) ? val : 0f;
}