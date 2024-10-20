using Godot;
using System;

public partial class ParticleSys : GpuParticles2D
{
    private void onFinished()
    {
        QueueFree();
    }
}
