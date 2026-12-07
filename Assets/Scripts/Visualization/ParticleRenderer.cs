using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Visualization
{
    /// <summary>
    /// Рисует частицы через Graphics.DrawMeshInstanced (HISM-аналог в Unity).
    /// Никакого ParticleSystem.
    /// </summary>
    public class ParticleRenderer : MonoBehaviour
    {
        public SimulationRunner Runner;
        public Mesh ParticleMesh;
        public Material ParticleMaterial;
        public float ParticleSize = 0.15f;

        // лимит инстансов за один вызов у Unity — 1023
        const int BatchSize = 1023;
        Matrix4x4[] _batch = new Matrix4x4[BatchSize];

        void Update()
        {
            if (Runner == null || Runner.Core == null) return;
            var list = Runner.Core.Particles;
            if (list.Count == 0) return;

            int drawn = 0;
            while (drawn < list.Count)
            {
                int n = Mathf.Min(BatchSize, list.Count - drawn);
                for (int i = 0; i < n; i++)
                {
                    var p = list[drawn + i];
                    _batch[i] = Matrix4x4.TRS(p.Position, Quaternion.identity, Vector3.one * ParticleSize);
                }
                Graphics.DrawMeshInstanced(ParticleMesh, 0, ParticleMaterial, _batch, n);
                drawn += n;
            }
        }
    }
}