// Tightly Coupled Systems & Loosely Coupled Systems (Lab 4)
Console.WriteLine("Tightly Coupled Systems");
TightlyCoupledSystem system = new TightlyCoupledSystem();
system.PerformOperation();

Console.WriteLine("Loosely Coupled Systems");
LooselyCoupledSystem systemA = new LooselyCoupledSystem(new ComponentA());
LooselyCoupledSystem systemB = new LooselyCoupledSystem(new ComponentB());
systemA.PerformOperation();
systemB.PerformOperation();


/*
    Loosely Coupled Systems: is the system has low dependency between its components, and the components can be easily replaced or modified without affecting the overall system. In a loosely coupled system, the components are independent and can communicate with each other through well-defined interfaces. This allows for greater flexibility and scalability, as changes to one component do not necessarily require changes to other components.
*/
#region Loosely Coupled System
public interface IComponent
{
    void Operation();
}

public class ComponentA : IComponent
{
    public void Operation()
    {
        Console .WriteLine("Component A operation");
    }
}

public class ComponentB : IComponent
{
    public void Operation()
    {
        Console.WriteLine("Component B operation");
    }
}
public class LooselyCoupledSystem
{
    private IComponent _component;

    public LooselyCoupledSystem(IComponent component)
    {
        _component = component;
    }

    public void PerformOperation()
    {
        _component.Operation();
    }
}
#endregion

/*
     Tightly Coupled System: is a system that has high dependency between its components, and the components are closely related. In a tightly coupled system, changes to one component can significantly affect other components. This reduces flexibility and scalability, as modifications to one component may require corresponding     changes to other components.
*/
#region Tightly Coupled System


public class TightlyCoupledSystem
{
    private ComponentA _componentA;
    private ComponentB _componentB;

    public TightlyCoupledSystem()
    {
        _componentA = new ComponentA();
        _componentB = new ComponentB();
    }

    public void PerformOperation()
    {
        _componentA.Operation();
        _componentB.Operation();
    }
}

#endregion