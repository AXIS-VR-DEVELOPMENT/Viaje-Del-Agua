using UnityEngine;

public class MeshController : MonoBehaviour
{
    public MeshRenderer[] firstObject;
    public MeshRenderer[] secondObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach(MeshRenderer mesh in secondObject)
        {
            mesh.enabled = false;
        }     
    }

    public void ChangeVisibleObject()
    {
        foreach(MeshRenderer mesh in firstObject)
        {
            mesh.enabled = false;
        }

        foreach (MeshRenderer mesh in secondObject)
        {
            mesh.enabled = true;
        }
    }
    
    
}
