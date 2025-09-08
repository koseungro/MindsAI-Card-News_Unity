using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;

public class NewtonsoftJsonExample : MonoBehaviour
{
    class JsonTestClass
    {

    }

    void Start()
    {
        JsonTestClass jTest1 = new JsonTestClass();
        string jsonData = JsonConvert.SerializeObject(jTest1); // object -> Json 문자열 변환(직렬화)

        JsonTestClass jTest2 = JsonConvert.DeserializeObject<JsonTestClass>(jsonData); // Json 문자열 -> object 변환(역직렬화)

    }



    public void Print()
    {

    }
}


