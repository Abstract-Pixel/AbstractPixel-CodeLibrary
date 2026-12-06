using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Base for a component that applies one Setting to its own object. It binds when enabled, waits for Settings to
    /// load, applies once, then applies again on every change. A kind only writes <see cref="Apply"/>.
    /// </summary>
    public abstract class SettingApplier<TSetting> : MonoBehaviour where TSetting : class, ISettingBackend
    {
        private SettingBinding<TSetting> binding;

        /// <summary>Put the Setting's value onto this object. Runs once after Settings load, then after every change.</summary>
        protected abstract void Apply(TSetting setting);

        /// <summary>Binds to the Setting. Call base.OnEnable() first if you override it.</summary>
        protected virtual void OnEnable()
        {
            if (binding == null)
            {
                binding = new SettingBinding<TSetting>(Apply);
            }
            binding.Bind();
        }

        /// <summary>Unbinds from the Setting. Call base.OnDisable() if you override it.</summary>
        protected virtual void OnDisable()
        {
            binding.Unbind();
        }
    }
}
