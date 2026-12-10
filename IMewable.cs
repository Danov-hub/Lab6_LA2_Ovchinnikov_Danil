using System;
using System.Collections.Generic;
using System.Text;

namespace LB_6
{
    /// <summary>
    /// Интерфейс для объектов, способных мяукать.
    /// </summary>
    public interface IMewable
    {
        /// <summary>
        /// Издает звук мяуканья.
        /// </summary>
        void Meow();
    }
}
