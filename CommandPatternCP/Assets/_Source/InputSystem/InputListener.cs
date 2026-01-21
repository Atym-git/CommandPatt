using UnityEngine;
using UnityEngine.InputSystem;

namespace _Source.InputSystem
{
    public class InputListener : MonoBehaviour
    {
        private readonly InputSystem_Actions _inputSystemActions = new InputSystem_Actions();
        
        private InputAction _characterMovement;
        
        private InputAction _prefabSpawn;
        private void Start()
        {
            Bind();
        }
        
        private void OnDestroy()
        {
            Unbind();
        }

        private void Bind()
        {
            _prefabSpawn = _inputSystemActions.Player.SpawnPrefab;
            _prefabSpawn.performed += SpawnPrefab;

            _characterMovement = _inputSystemActions.Player.MoveCharacter;
            _characterMovement.performed += MoveCharacter;
        }

        private void MoveCharacter(InputAction.CallbackContext obj)
        {
            
        }
        private void SpawnPrefab(InputAction.CallbackContext obj)
        {
            
        }

        private void Unbind()
        {
            _prefabSpawn.performed -= SpawnPrefab;
            _characterMovement.performed -= MoveCharacter;
        }
    }
}