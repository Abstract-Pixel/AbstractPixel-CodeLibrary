namespace AbstractPixel.Settings
{
    /// <summary>The Terrain Quality options a new Terrain Quality Setting starts with.</summary>
    internal static class TerrainQualityPresets
    {
        // Ultra is last, so option numbers saved before it still match.
        internal static TerrainOptionData[] LowToUltra()
        {
            return new TerrainOptionData[] { Low(), Medium(), High(), Ultra() };
        }

        private static TerrainOptionData Low()
        {
            return new TerrainOptionData
            {
                PixelError = 10.0f,
                BaseMapDistance = 500.0f,
                DetailDensityScale = 0.25f,
                DetailDistance = 40.0f,
                TreeDistance = 1000.0f,
                BillboardStart = 30.0f,
                FadeLength = 5.0f,
                MaxMeshTrees = 20
            };
        }

        private static TerrainOptionData Medium()
        {
            return new TerrainOptionData
            {
                PixelError = 5.0f,
                BaseMapDistance = 1000.0f,
                DetailDensityScale = 0.5f,
                DetailDistance = 80.0f,
                TreeDistance = 2500.0f,
                BillboardStart = 50.0f,
                FadeLength = 10.0f,
                MaxMeshTrees = 50
            };
        }

        private static TerrainOptionData High()
        {
            return new TerrainOptionData
            {
                PixelError = 1.0f,
                BaseMapDistance = 2000.0f,
                DetailDensityScale = 1.0f,
                DetailDistance = 150.0f,
                TreeDistance = 5000.0f,
                BillboardStart = 100.0f,
                FadeLength = 20.0f,
                MaxMeshTrees = 100
            };
        }

        private static TerrainOptionData Ultra()
        {
            return new TerrainOptionData
            {
                PixelError = 1.0f,
                BaseMapDistance = 4000.0f,
                DetailDensityScale = 1.0f,
                DetailDistance = 250.0f,
                TreeDistance = 5000.0f,
                BillboardStart = 200.0f,
                FadeLength = 30.0f,
                MaxMeshTrees = 200
            };
        }
    }
}
