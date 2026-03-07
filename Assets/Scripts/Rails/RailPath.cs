using UnityEngine;
using System.Collections.Generic;


public class RailPath : MonoBehaviour
{
    [Tooltip("Waypoints in order (WP_00 -> WP_01 -> ..)")]
    public List<Transform> waypoints = new();

    public int Count => waypoints.Count;
    public Transform Get(int i) => waypoints[Mathf.Clamp(i, 0, waypoints.Count - 1)];
}
