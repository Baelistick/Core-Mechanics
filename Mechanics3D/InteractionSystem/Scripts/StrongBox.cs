using Godot;
using System;

namespace CoreMechanics.Mechanics3D.InteractionSystem
{
    // Hereda de StaticBody3D (o Node3D) y firma el contrato IInteractable
    public partial class StrongBox : StaticBody3D, IInteractable
    {
        private bool _isOpen = false;

		public string GetInteractionMessage()
		{
			if (_isOpen == true)
			{
				return "Close StrongBox";
			}else
			{
				return "Open StrongBox";
			}
		}

		public void Interact(Node3D interactor)
		{
			_isOpen = !_isOpen;

			if(_isOpen)
			{
				GD.Print("Caja fuerte ABIERTA. Has introducido la combinación correcta.");
			}
			else
			{
				GD.Print("Caja fuerte CERRADA y asegurada.");
			}
		}
    }
}
