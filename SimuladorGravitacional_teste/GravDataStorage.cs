namespace SimuladorGravitacional
{
    public abstract class GravDataStorage //nossa classe abstrata pra ser que define como salvar e carregar
    {
        public abstract void SaveInitialConfiguration(Universo u, int totalIterations, string filePath);
        // recebe totalIterations para manter o header consistente
        public abstract void SaveIterationState(Universo u, int iteration, int totalIterations, string filePath);
        public abstract Universo LoadConfiguration(string filePath, out int totalIterations, out double dt);
    }
}
