using UnityEngine;
using System.Collections.Generic;
using Unity.Cinemachine;

[System.Serializable]
public struct PanelCamEntry
{
    public string id;  //Nombre del panel
    public CinemachineCamera vCam; //Cámara virtual asociada
}

public class CineCameraController : MonoBehaviour
{
    [SerializeField] List<PanelCamEntry> panelCams = new();
    [SerializeField] int activePriority = 20;
    [SerializeField] int inactivePriority = 5;

    Dictionary<string, CinemachineCamera> panelCamDict;
    private void Awake()
    {
        // Inicializar el diccionario
        panelCamDict = new Dictionary<string, CinemachineCamera>();
        foreach (var entry in panelCams)
        {
            if(entry.vCam == null || string.IsNullOrEmpty(entry.id)) continue;

            panelCamDict[entry.id] = entry.vCam;
            
        }
    }

    public void Focus(string id)
    {
        if(!panelCamDict.TryGetValue(id, out var vCam))
        {
            Debug.LogWarning($"CineCameraController: No se encontró cámara para el panel con id '{id}'");
            return;
        }

        // Aumentar la prioridad de la cámara del panel enfocado y bajar la de las demás
        foreach (var entry in panelCamDict)
        {
            entry.Value.Priority = (entry.Key == id) ? activePriority : inactivePriority;
        }
    }

    public void RegisterCam(string id, CinemachineCamera vCam, bool overwrite = true)
    {
        if (string.IsNullOrEmpty(id) || vCam == null) return;

        if (panelCamDict.ContainsKey(id))
        {
            if (!overwrite) return;
            panelCamDict[id] = vCam;
        }
        else
        {
            panelCamDict.Add(id, vCam);
        }

        vCam.Priority = inactivePriority;
    }
    
}
