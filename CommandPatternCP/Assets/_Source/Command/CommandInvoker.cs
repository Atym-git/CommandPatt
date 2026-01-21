using System.ComponentModel;
using UnityEngine;

namespace _Source.Command
{
    public class CommandInvoker
    {
        public void Execute(ICommand command)
        {
            command.Execute();
        }

        public void Undo(ICommand command)
        {
            command.Undo();
        }
    }
}