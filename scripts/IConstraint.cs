using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NELDER
{
    public interface IConstraint
    {
        /// <summary>
        /// Вычисляет значение g(x). Ограничение считается выполненным если g(x) <= 0.
        /// </summary>
        double Evaluate(double[] x);

        /// <summary>
        /// Быстрая проверка: true если g(x) <= 0.
        /// </summary>
        bool IsSatisfied(double[] x)
        {
            return Evaluate(x) <= 0.0;
        }

        /// <summary>
        /// (Опционально) Подсказка по ожидаемой размерности входного вектора.
        /// Если возвращает -1 — размерность не фиксирована и функция должна сама проверять.
        /// </summary>
        int ExpectedDimension { get; }
    }

}
