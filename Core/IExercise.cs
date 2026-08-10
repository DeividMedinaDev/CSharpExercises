public interface IExercise
{
    string Name { get; }
    string Level { get; }
    void Execute();
}