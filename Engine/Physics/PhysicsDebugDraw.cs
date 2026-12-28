using System.Numerics;
using Engine.Rendering;
using nkast.Aether.Physics2D.Collision.Shapes;
using nkast.Aether.Physics2D.Dynamics;
using Raylib_cs;
using PhysicsVector2 = nkast.Aether.Physics2D.Common.Vector2;

namespace Engine.Physics;

class PhysicsDebugDraw
{
    public static void Draw(World world, IRenderer renderer)
    {
        foreach (var body in world.BodyList)
        {
            if (!body.Enabled) continue;

            foreach (var fixture in body.FixtureList)
            {
                Color color = GetColor(body, fixture);

                switch (fixture.Shape)
                {
                    case PolygonShape poly:
                        DrawPolygon(body, poly, color, renderer);
                        break;
                    case CircleShape circle:
                        DrawCircle(body, circle, color, renderer);
                        break;
                    case EdgeShape edge:
                        DrawSegment(body, edge.Vertex1, edge.Vertex2, color, renderer);
                        break;
                    case ChainShape chain:
                        DrawChain(body, chain, color, renderer);
                        break;
                }
            }
        }
    }

    private static void DrawPolygon(Body body, PolygonShape poly, Color color, IRenderer renderer)
    {
        int count = poly.Vertices.Count;
        for (int i = 0; i < count; i++)
        {
            var a = poly.Vertices[i];
            var b = poly.Vertices[(i + 1) % count];
            DrawSegment(body, a, b, color, renderer);
        }
    }

    private static void DrawCircle(Body body, CircleShape circle, Color color, IRenderer renderer)
    {
        Vector2 center = ToNumerics(body.GetWorldPoint(circle.Position));
        renderer.DrawCircleLines(center, circle.Radius, color);

        var edge = circle.Position + new PhysicsVector2(circle.Radius, 0f);
        renderer.DrawLine(center, ToNumerics(body.GetWorldPoint(edge)), color);
    }

    private static void DrawChain(Body body, ChainShape chain, Color color, IRenderer renderer)
    {
        for (int i = 0; i < chain.Vertices.Count; i++)
            DrawSegment(body, chain.Vertices[i], chain.Vertices[i + 1], color, renderer);
    }

    private static void DrawSegment(Body body, PhysicsVector2 localA, PhysicsVector2 localB, Color color, IRenderer renderer)
    {
        renderer.DrawLine(
            ToNumerics(body.GetWorldPoint(localA)),
            ToNumerics(body.GetWorldPoint(localB)),
            color
        );
    }

    private static Color GetColor(Body body, Fixture fixture)
    {
        if (fixture.IsSensor) return Color.Yellow;

        return body.BodyType switch
        {
            BodyType.Static     => Color.Green,
            BodyType.Kinematic  => Color.SkyBlue,
            BodyType.Dynamic    => Color.Magenta,
            _                   => Color.White
        };
    }

    private static Vector2 ToNumerics(PhysicsVector2 v) => new(v.X, v.Y);
}