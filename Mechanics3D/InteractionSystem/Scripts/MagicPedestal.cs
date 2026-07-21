using Godot;
using System;

namespace CoreMechanics.Mechanics3D.InteractionSystem
{
	public partial class MagicPedestal : StaticBody3D, IInteractable
	{
		[Export] private MeshInstance3D _meshVisual;

		public string GetInteractionMessage()
        {
            return "Canalizar Energía";
        }

		public void Interact(Node3D interactor)
		{
			GD.Print("¡Energía mística canalizada! El pedestal reacciona...");

			if (_meshVisual != null)
            {
                StandardMaterial3D material = new StandardMaterial3D();
                
                // Tu fórmula para colores aleatorios está 100% perfecta:
                material.AlbedoColor = new Color(
                    (float)GD.RandRange(0.0f, 1.0f), 
                    (float)GD.RandRange(0.0f, 1.0f), 
                    (float)GD.RandRange(0.0f, 1.0f)
                );

				_meshVisual.MaterialOverride = material;
			}
		}
    }
	
}

