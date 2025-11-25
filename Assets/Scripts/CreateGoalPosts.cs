using UnityEngine;

[ExecuteInEditMode]
public class CreateGoalPosts : MonoBehaviour
{
    [Header("Goal Dimensions")]
    public float goalWidth = 7.32f;
    public float goalHeight = 2.44f;
    public float goalDepth = 2f;
    public float postRadius = 0.1f;
    
    [Header("Colors")]
    public Color postColor = Color.white;
    public Color netColor = new Color(1f, 1f, 1f, 0.3f);
    
    [ContextMenu("Create Goal Posts")]
    public void CreateGoal()
    {
        foreach (Transform child in transform)
        {
            if (Application.isPlaying)
                Destroy(child.gameObject);
            else
                DestroyImmediate(child.gameObject);
        }
        
        Material postMaterial = new Material(Shader.Find("Standard"));
        postMaterial.color = postColor;
        
        Material netMaterial = new Material(Shader.Find("Standard"));
        netMaterial.color = netColor;
        netMaterial.SetFloat("_Mode", 3);
        netMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        netMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        netMaterial.SetInt("_ZWrite", 0);
        netMaterial.DisableKeyword("_ALPHATEST_ON");
        netMaterial.EnableKeyword("_ALPHABLEND_ON");
        netMaterial.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        netMaterial.renderQueue = 3000;
        
        CreatePost("LeftPost", new Vector3(-goalWidth / 2, goalHeight / 2, 0), postRadius, goalHeight, postMaterial);
        CreatePost("RightPost", new Vector3(goalWidth / 2, goalHeight / 2, 0), postRadius, goalHeight, postMaterial);
        CreatePost("TopBar", new Vector3(0, goalHeight, 0), postRadius, goalWidth, postMaterial, true);
        
        CreateNet("Net", netMaterial);
        
        Debug.Log("Goal created: " + gameObject.name);
    }
    
    void CreatePost(string name, Vector3 position, float radius, float height, Material material, bool horizontal = false)
    {
        GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        post.name = name;
        post.transform.SetParent(transform);
        post.transform.localPosition = position;
        
        if (horizontal)
        {
            post.transform.localRotation = Quaternion.Euler(0, 0, 90);
            post.transform.localScale = new Vector3(radius * 2, height / 2, radius * 2);
        }
        else
        {
            post.transform.localScale = new Vector3(radius * 2, height / 2, radius * 2);
        }
        
        post.GetComponent<Renderer>().material = material;
        
        Collider collider = post.GetComponent<Collider>();
        if (collider != null)
        {
            if (Application.isPlaying)
                Destroy(collider);
            else
                DestroyImmediate(collider);
        }
    }
    
    void CreateNet(string name, Material material)
    {
        GameObject net = GameObject.CreatePrimitive(PrimitiveType.Quad);
        net.name = name;
        net.transform.SetParent(transform);
        net.transform.localPosition = new Vector3(0, goalHeight / 2, -goalDepth / 2);
        net.transform.localRotation = Quaternion.Euler(0, 0, 0);
        net.transform.localScale = new Vector3(goalWidth, goalHeight, 1);
        
        net.GetComponent<Renderer>().material = material;
        
        Collider collider = net.GetComponent<Collider>();
        if (collider != null)
        {
            if (Application.isPlaying)
                Destroy(collider);
            else
                DestroyImmediate(collider);
        }
    }
    
    void Start()
    {
        if (Application.isPlaying && transform.childCount == 0)
        {
            CreateGoal();
        }
    }
}
