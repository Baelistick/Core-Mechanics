using Godot;
using System;

namespace CoreMechanics.Mechanics3D.InteractionSystem
{
	public interface IInteractable
	{
		void Interact(Node3D interactor);
		string GetInteractionMessage();
    }
}