using UnityEngine;

namespace _Source.Command
{
    public interface ICommand
    {
        public void Execute();

        public void Undo();
    }
}