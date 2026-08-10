IExercise currentExercise = new EvenFactorialExercise();

Console.WriteLine($"Executing now: {currentExercise.Name}- Level: {currentExercise.Level}");

currentExercise.Execute();

Console.ReadLine();
