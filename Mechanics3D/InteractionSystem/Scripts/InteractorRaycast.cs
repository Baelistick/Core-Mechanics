using Godot;
using System;

namespace CoreMechanics.Mechanics3D.InteractionSystem
{
	public partial class InteractorRaycast : Node3D
	{
		[Export] private RayCast3D _raycast;
		private GodotObject _lastViewObject = null;
		public override void _PhysicsProcess(double delta)
		{
			GodotObject actualObject = _raycast.GetCollider();
			if (actualObject != _lastViewObject)
			{
				_lastViewObject = actualObject;
				if (actualObject == null)
				{
					GD.Print("Mirando a la nada...");
				}else if (actualObject is IInteractable)
				{
					GD.Print("--> [E] Entrando a zona interactuable: " + actualObject.ToString());
				}
				else
				{
					GD.Print("--> Objeto sin interacción detectado.");
				}
    		}

			if (actualObject is IInteractable interactuable)
			{
        		if (Input.IsActionJustPressed("interact"))
				{
					interactuable.Interact(this);
				}
    		}
		}
	}
}
