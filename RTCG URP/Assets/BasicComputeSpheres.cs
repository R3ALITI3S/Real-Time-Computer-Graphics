
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicComputeSpheres : MonoBehaviour
{
    public int SphereAmount = 17;
    public ComputeShader Shader;
    public GameObject Prefab;

    [Header("Spawn Area")]
    public float Radius = 5f;

    ComputeBuffer resultBuffer;
    int kernel;
    uint threadGroupSize;
    Vector3[] output;

    Transform[] instances;

    void Start()
{
    //program we're executing
    kernel = Shader.FindKernel("Spheres");
    Shader.GetKernelThreadGroupSizes(kernel, out threadGroupSize, out _, out _);

    //buffer on the gpu in the ram
    resultBuffer = new ComputeBuffer(SphereAmount, sizeof(float) * 3);
    output = new Vector3[SphereAmount];

    //spheres we use for visualisation
    instances = new Transform[SphereAmount];

    for (int i = 0; i < SphereAmount; i++)
    {
        instances[i] = Instantiate(Prefab, transform).transform;
    }
}

    void Update()
    {
        Shader.SetFloat("Time", Time.time);
        Shader.SetFloat("Radius", Radius);

        Shader.SetBuffer(kernel, "Result", resultBuffer);

        int threadGroups = (int)((SphereAmount + threadGroupSize - 1) / threadGroupSize);

        Shader.Dispatch(kernel, threadGroups, 1, 1);

        resultBuffer.GetData(output);

        for (int i = 0; i < instances.Length; i++)
        {
            instances[i].localPosition = output[i];
        }
    }

    void OnDestroy()
    {
        if (resultBuffer != null)
            resultBuffer.Dispose();
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, Radius);
    }
}