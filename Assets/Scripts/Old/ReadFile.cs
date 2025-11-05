using UnityEngine;
using System.IO;
using System.Threading;
public class ReadFile : MonoBehaviour
{
    const int count = 10;
    float[] time = new float[count];
    Vector3[] pos = new Vector3[count];
    Vector3[] rotAxis = new Vector3[count];
    float[] theta = new float[count];

    //To avoid tampering of these data
    public float[] GetTime {  get { return time; } }
    public Vector3[] GetPos { get { return pos; } }
    public Vector3[] GetRotAxis { get { return rotAxis; } }
    public float[] GetTheta { get { return theta; } }

    void Awake()
    {
        int index = 0;
        StreamReader reader = new StreamReader("C:\\Users\\vaibh\\Documents\\git\\ComputerAnimation\\Assets\\Files\\keyframes.txt");
        try
        {
            do
            {
                string line = reader.ReadLine();
                string[] data = line.Split(' ');

                time[index] = float.Parse(data[0]);
                pos[index] = new Vector3(ParseFloat(data[1]), ParseFloat(data[2]), ParseFloat(data[3]));
                rotAxis[index] = new Vector3(ParseFloat(data[4]), ParseFloat(data[5]), ParseFloat(data[6]));
                theta[index] = ParseFloat(data[7]);
                
                index++;
            }
            while (reader.Peek() != -1);
        }
        catch
        {
            //AddListItem("File is empty");
        }
        finally
        {
            reader.Close();
        }
    }


    float ParseFloat(string info)
    {
        return float.Parse(info);
    }
}
