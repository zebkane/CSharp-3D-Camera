using Raylib_cs;

const int WINDOW_WIDTH = 800;
const int WINDOW_HEIGHT = 480;
const int TARGET_FPS = 60;

Raylib.InitWindow(WINDOW_WIDTH, WINDOW_HEIGHT, "3D Shapes");
Raylib.SetTargetFPS(TARGET_FPS);

Camera camera = new();
RectangularPrism simpleShape = new(-300f, 200f, 1f, 500f, 100f, 5f);
RectangularPrism simpleShape2 = new(100f, 0f, 2f, 50f, 50f, 2f);
Renderer renderer = new(camera, WINDOW_WIDTH, WINDOW_HEIGHT);

while (!Raylib.WindowShouldClose())
{
  Raylib.BeginDrawing();
  Raylib.ClearBackground(Color.RayWhite);

  renderer.RenderVertices(camera, simpleShape.vertices, simpleShape.vertexSize);
  renderer.RenderEdges(camera, simpleShape.edges, simpleShape.vertices);

  renderer.RenderVertices(camera, simpleShape2.vertices, simpleShape2.vertexSize);
  renderer.RenderEdges(camera, simpleShape2.edges, simpleShape2.vertices);

  // Move
  if (Raylib.IsKeyDown(KeyboardKey.D)) camera.Move(-4f, 0, 0);
  if (Raylib.IsKeyDown(KeyboardKey.A)) camera.Move(4f, 0, 0);
  if (Raylib.IsKeyDown(KeyboardKey.W)) camera.Move(0, 0, -0.02f);
  if (Raylib.IsKeyDown(KeyboardKey.S)) camera.Move(0, 0, 0.02f);
  if (Raylib.IsKeyDown(KeyboardKey.LeftControl)) camera.Move(0, -4f, 0);
  if (Raylib.IsKeyDown(KeyboardKey.Space)) camera.Move(0, 4f, 0);

  Raylib.EndDrawing();
}

Raylib.CloseWindow();

class Camera()
{
  public float x = 0f;
  public float y = 0f;
  public float z = 0f;

  public void Move(float deltaX, float deltaY, float deltaZ)
  {
    x += deltaX;
    y += deltaY;
    z += deltaZ;
  }

  public float[] VertexToCameraVertex(float[] vertex)
  {
    return [vertex[0] + x, vertex[1] + y, vertex[2] + z];
  }
}

class Renderer(Camera camera, int windowWidth, int windowHeight)
{
  private readonly Camera camera = camera;
  private readonly int width = windowWidth;
  private readonly int height = windowHeight;

  public float[] VertexToViewportVertex(float[] vertex)
  {
    return [vertex[0] + (float)width / 2, vertex[1] + (float)height / 2];
  }

  public static float[] ProjectVertex(float[] vertex)
  {
    return [vertex[0] / vertex[2], vertex[1] / vertex[2]];
  }

  public void RenderVertices(Camera camera, float[][] vertices, float vertexSize)
  {
    const float near = 0.1f;

    for (int i = 0; i < vertices.Length; i++)
    {
      float[] vertex = vertices[i];
      float[] cameraVertex = camera.VertexToCameraVertex(vertex);

      if (cameraVertex[2] <= near) continue;

      float[] projectedVertex = ProjectVertex(cameraVertex);
      float[] viewportVertex = VertexToViewportVertex(projectedVertex);
      Raylib.DrawRectangle((int)viewportVertex[0], (int)viewportVertex[1], (int)vertexSize, (int)vertexSize, Color.Black);
    }
  }

  public void RenderEdges(Camera camera, int[][] edges, float[][] vertices)
  {
    const float near = 0.1f;

    for (int i = 0; i < edges.Length; i++)
    {
      int[] edge = edges[i];
      float[] startVertex = vertices[edge[0]];
      float[] endVertex = vertices[edge[1]];

      float[] cameraStartVertex = camera.VertexToCameraVertex(startVertex);
      float[] cameraEndVertex = camera.VertexToCameraVertex(endVertex);

      bool startVisible = cameraStartVertex[2] >= near;
      bool endVisible = cameraEndVertex[2] >= near;

      if (!startVisible && !endVisible) continue;

      if (!startVisible) cameraStartVertex = ClipToNear(cameraStartVertex, cameraEndVertex, near);
      else if (!endVisible) cameraEndVertex = ClipToNear(cameraEndVertex, cameraStartVertex, near);

      float[] projectedStartVertex = ProjectVertex(cameraStartVertex);
      float[] projectedEndVertex = ProjectVertex(cameraEndVertex);

      float[] viewportStartVertex = VertexToViewportVertex(projectedStartVertex);
      float[] viewportEndVertex = VertexToViewportVertex(projectedEndVertex);

      Raylib.DrawLine((int)viewportStartVertex[0], (int)viewportStartVertex[1], (int)viewportEndVertex[0], (int)viewportEndVertex[1], Color.Black);
    }
  }

  private static float[] ClipToNear(float[] behind, float[] inFront, float near)
  {
    float t = (near - behind[2]) / (inFront[2] - behind[2]);
    return [
        behind[0] + t * (inFront[0] - behind[0]),
        behind[1] + t * (inFront[1] - behind[1]),
        near
    ];
  }
}

class RectangularPrism(float x, float y, float z, float width, float height, float depth)
{
  private float x = x;
  private float y = y;
  private float z = z;
  private readonly float width = width;
  private readonly float height = height;
  private readonly float depth = depth;
  public int vertexSize = 2;
  public float[][] vertices = SetVertices(x, y, z, width, height, depth);

  public void Move(float deltaX, float deltaY, float deltaZ)
  {
    x += deltaX;
    y += deltaY;
    z += deltaZ;
    vertices = SetVertices(x, y, z, width, height, depth);
  }

  private static float[][] SetVertices(float x, float y, float z, float width, float height, float depth)
  {
    return [
      [x, y, z], [x, y + height, z], [x + width, y + height, z], [x + width, y, z],
      [x, y, z + depth], [x, y + height, z + depth], [x + width, y + height, z + depth], [x + width, y, z + depth]
    ];
  }

  public int[][] edges = [
      [0, 1],
      [1, 2],
      [2, 3],
      [3, 0],
      [4, 5],
      [5, 6],
      [6, 7],
      [7, 4],
      [0, 4],
      [1, 5],
      [2, 6],
      [3, 7],
    ];
}