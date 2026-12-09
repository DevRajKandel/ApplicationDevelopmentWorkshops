namespace VariablesAndDataTypes
{
class Circle
{
    const double PI = 3.14;


    public double Area(int radius)
        {

            return Circle.PI * Math.Pow(radius,2);
        
            
        }

    public double Perimeter(int radius)
        {
            return 2*Circle.PI*radius;

        }    

}
}

