using LiquidSnake.Utils;
using Unity.VisualScripting;
using UnityEngine;

namespace LiquidSnake.Utils
{
    /// <summary>
    /// Componente auxiliar para poder resetear un objeto controlado por visual scripting a través de la interfaz IResetteable
    /// central del juego, lanzando un trigger con el nombre especificado en el canal de eventos de Visual Scripting.
    /// </summary>
    public class VisualScriptingResetteable : MonoBehaviour, IResetteable
    {
        [SerializeField]
        [Tooltip("Name of the event that will be triggered when the Reset method is called on the IResetteable.")]
        private string eventName = "reset";

        //----------------------------------------------------------------------------
        //              Implementación de IResetteable
        //----------------------------------------------------------------------------
        #region Métodos públicos e implementación de IResetteable

        public void Reset()
        {
            CustomEvent.Trigger(gameObject, eventName);
        } // Reset
        #endregion
    } // VisualScriptingResetteable
} // namespace LiquidSnake.Utils
