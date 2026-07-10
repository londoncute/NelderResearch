namespace NELDER
{
    public interface IDomainConstraint
    {
        void Apply(ref double[] x);       // корректировка точки
        bool IsInside(double[] x);        // проверка нахождения в области
        double Penalty(double[] x);       // штраф за выход
    }

}