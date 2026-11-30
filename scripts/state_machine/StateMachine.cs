using Godot;
using System;
using System.Collections.Generic;

[GlobalClass]
public partial class StateMachine : Node
{
    [Export] public State StartingState { get; set; }

    private State currentState;
    public State CurrentState => currentState;

    public override void _Ready()
    {
        foreach (var node in GetChildren())
        {
            if (node is not State state)
                continue;

            state.StateMachine = this;
        }

        if (StartingState != null)
            ChangeState(StartingState);
    }

    public void ChangeState(State newState)
    {
        if (currentState != null)
        {
            currentState.Exit();
        }

        currentState = newState;

        if (currentState != null)
            currentState.Enter();
    }

    public void Update(double delta)
    {
        if (currentState != null)
            currentState.Update(delta);
    }

    public void PhysicsUpdate(double delta)
    {
        if (currentState != null)
            currentState.PhysicsUpdate(delta);
    }
}