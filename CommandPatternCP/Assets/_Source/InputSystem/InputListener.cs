using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Source.InputSystem
{
    public class InputListener : MonoBehaviour
    {
        InputSystem_Actions inputSystem_Actions = new InputSystem_Actions();
        
        InputAction characterMovement;
        
        InputAction prefabSpawn;
        private void Start()
        {
            Bind();
        }

        private void Bind()
        {

            InputAction prefabSpawn = inputSystem_Actions.Player.SpawnPrefab;
            prefabSpawn.performed += SpawnPrefab;

            InputAction characterMovement = inputSystem_Actions.Player.MoveCharacter;
            characterMovement.performed += MoveCharacter;
        }

        private void MoveCharacter(InputAction.CallbackContext obj)
        {
            
        }
        private void SpawnPrefab(InputAction.CallbackContext obj)
        {
            
        }

        private void OnDestroy()
        {
            Unbind();
        }

        private void Unbind()
        {
            prefabSpawn.performed -= SpawnPrefab;
            characterMovement.performed -= MoveCharacter;
        }
    }
}