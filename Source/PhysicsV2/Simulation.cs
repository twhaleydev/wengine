namespace WEngine_SDL.Source.PhysicsV2
{
    public class Simulation
    {
        public const double DEFAULT_SIMULATION_SPEED = 1.0 / 60.0;

        private double _accumulator = 0;

        public double SimulationSpeed { get; set; } = DEFAULT_SIMULATION_SPEED;

        public void Simulate(double dt)
        {
            dt = Math.Min(dt, 0.1f);

            _accumulator += dt;

            while (_accumulator >= SimulationSpeed)
            {
                Step(SimulationSpeed);
                _accumulator -= SimulationSpeed;
            }
        }

        private void Step(double dt)
        {

        }
    }
}
