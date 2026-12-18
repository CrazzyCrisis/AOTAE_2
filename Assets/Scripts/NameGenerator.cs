using System.Linq;
using UnityEngine;

public class NameGenerator : MonoBehaviour
{
    public static NameGenerator instance;
    [SerializeField] private string[] names = { "Aria", "Kael", "Lyra", "Orion", "Soren", "Sus", "Meldin", "David", "Nicole", "John Cena", "Mike", "Juwan", "Damien", "Batman", "Alfred","Olivia", "Emma", "Amelia", "Charlotte", "Sophia", "Mia", "Isabella", "Evelyn", "Ava", "Sofia", "Liam", "Noah", "Oliver", "Theodore", "James", "Henry", "Mateo", "Elijah", "Lucas", "William" };
    private string[] usedNames;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        //Debug.Log("Generated Name: " + GetRandomName());
    }

    public string GetRandomName()
    {
        string first = names[Random.Range(0, names.Length)];

        if (usedNames == null)
        {
            usedNames = new string[] { first };
            return $"{first}";
        }
        else
        {
            foreach (var name in usedNames)
            {
                if (name == first)
                {
                    return GetRandomName(); // Recursively call until a unique name is found
                }
            }
            usedNames = usedNames.Append(first).ToArray();
            return $"{first}";
        }
    }
}