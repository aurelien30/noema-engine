using System;

public class Engine
{
    private bool isRunning = true; // Contrôle si le moteur tourne

    public void Run()
    {
        Initialize(); // Prépare le moteur

        while (isRunning) // Boucle principale
        {
            Update(); // Met à jour les systèmes
        }

        Shutdown(); // Termine proprement
    }

    private void Initialize()
    {
        Console.WriteLine("Engine started"); // Indique que le moteur démarre
    }

    private void Update()
    {
        // Ici on mettra les futurs systèmes : input, combat, narration
        Console.WriteLine("Engine updating..."); // <-- Correct

        isRunning = false; // Stoppe la boucle après une itération pour test
    }

    private void Shutdown()
    {
        Console.WriteLine("Engine stopped"); // Indique que le moteur est fermé
    }
}
