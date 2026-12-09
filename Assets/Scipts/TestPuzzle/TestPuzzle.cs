using UnityEngine;

public class TestPuzzle : MonoBehaviour
{
    [SerializeField] private TestPlace placed;
    [SerializeField] public GameObject Offering;
    [SerializeField] public TestPlace Pedestal;
    [SerializeField] public GameObject Eyes;
    [SerializeField] private Material greenMaterial;
    [SerializeField] private Material redMaterial;
    [SerializeField] public GameObject StoneBlock;


    public void CheckItem()
    {
        if(Pedestal.placedItemPrefab == Offering)
        {
            Debug.Log("HURRRAY");
            ChangeEyes(greenMaterial);

            StoneBlock.SetActive(false);
        }
        else
        {
            Debug.Log("NO");
            ChangeEyes(redMaterial);
        }
    }

    private void ChangeEyes(Material material)
    {
        if (Eyes == null)
        {
            return;
        }

        foreach (Transform child in Eyes.transform)
        {
            Renderer eyeRenderer = child.GetComponent<Renderer>();

            if (eyeRenderer != null)
            {
                eyeRenderer.material = material;
            }
        }
    }

}
