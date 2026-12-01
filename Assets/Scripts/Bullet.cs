using UnityEngine;

//yellow bullet, raycasts every frame so it cant skip through thin walls
//officer = officer gone, wall = bullet gone
public class Bullet : MonoBehaviour
{
    const float MaxLife = 2f;

    Vector2 dir;
    float speed;
    Transform shooter;
    float life;

    static Sprite square;

    public static void Spawn(Vector2 pos, Vector2 dir, float speed, Transform shooter)
    {
        if (square == null)
        {
            var tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            square = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }

        var go = new GameObject("Bullet");
        go.transform.position = pos;
        //long side points the way its flying
        go.transform.right = dir;
        go.transform.localScale = new Vector3(0.25f, 0.08f, 1f);

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = square;
        sr.color = new Color(1f, 0.85f, 0.1f);
        sr.sortingOrder = 3;

        var b = go.AddComponent<Bullet>();
        b.dir = dir.normalized;
        b.speed = speed;
        b.shooter = shooter;
    }

    void Update()
    {
        life += Time.deltaTime;
        if (life > MaxLife) { Destroy(gameObject); return; }

        float step = speed * Time.deltaTime;
        if (step <= 0f) return; //paused

        //check everything between here and the next spot
        var hits = Physics2D.RaycastAll(transform.position, dir, step);
        foreach (var hit in hits)
        {
            var col = hit.collider;

            //ignore the player who shot it
            if (shooter != null && col.transform.IsChildOf(shooter)) continue;

            //officer body, not the sight cone
            if (col.CompareTag("Officer"))
            {
                col.gameObject.SetActive(false);
                Debug.Log("[Pistol] hit " + col.name);
                Destroy(gameObject);
                return;
            }

            //skip other triggers (sight cones, goal, alarm, pickups)
            if (col.isTrigger) continue;

            //anything solid is a wall
            Destroy(gameObject);
            return;
        }

        transform.position += (Vector3)(dir * step);
    }
}
