using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace NooMiBetter
{
    public sealed class MapWorkshop : MonoBehaviour
    {
        private const float FloorY = -1.225f;
        private readonly List<ObstacleDefinition> items = new List<ObstacleDefinition>();
        private readonly List<GameObject> spawned = new List<GameObject>();
        private int selectedIndex = -1;
        private int selectedSlot;

        public bool Active { get; private set; }
        public int Count { get { return items.Count; } }
        public int SelectedIndex { get { return selectedIndex; } }
        public int SelectedSlot { get { return selectedSlot; } }

        private void Awake()
        {
            selectedSlot = Mathf.Clamp(PlayerPrefs.GetInt("nmb_map_slot", 0), 0, 4);
        }

        public void NextSlot()
        {
            selectedSlot = (selectedSlot + 1) % 5;
            PlayerPrefs.SetInt("nmb_map_slot", selectedSlot);
            PlayerPrefs.Save();
        }

        public void Toggle()
        {
            Active = !Active;
            if (!Active) Select(-1);
        }

        public void AddObstacle()
        {
            AddObstacleAt(new Vector3(Random.Range(-2.5f, 2.5f), FloorY, Random.Range(-1.5f, 1.5f)));
        }

        public void AddObstacleAt(Vector3 groundPoint)
        {
            if (!Active || items.Count >= 300) return;
            Vector3 scale = new Vector3(Random.Range(.35f, .9f), Random.Range(.25f, .8f), Random.Range(.3f, .8f));
            var data = new ObstacleDefinition {
                position = new Vector3(Mathf.Clamp(groundPoint.x, -5.5f, 5.5f), FloorY + scale.y * .5f,
                    Mathf.Clamp(groundPoint.z, -2.7f, 2.7f)),
                scale = scale,
                color = Color.HSVToRGB(Random.value, .65f, .95f),
                rotation = Random.Range(0, 4) * 90f
            };
            items.Add(data);
            Spawn(data);
            Select(spawned.Count - 1);
        }

        private void Update()
        {
            if (!Active) return;
            if (Input.GetMouseButtonDown(0))
            {
                if (IsPointerOverUi()) return;
                Ray ray = Camera.main != null ? Camera.main.ScreenPointToRay(Input.mousePosition) : new Ray();
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 100f))
                {
                    int hitIndex = spawned.IndexOf(hit.collider.gameObject);
                    if (hitIndex >= 0) { Select(hitIndex); return; }
                }
                MovePointerToGround(ray, true);
            }
            if (selectedIndex >= 0 && Input.GetMouseButton(0) &&
                !IsPointerOverUi())
            {
                Ray ray = Camera.main != null ? Camera.main.ScreenPointToRay(Input.mousePosition) : new Ray();
                MovePointerToGround(ray, false);
            }
            if (selectedIndex >= 0 && Mathf.Abs(Input.GetAxis("Mouse ScrollWheel")) > .001f)
                RotateSelected(Input.GetAxis("Mouse ScrollWheel") * 45f);
            if (selectedIndex >= 0 && (Input.GetKeyDown(KeyCode.Delete) || Input.GetKeyDown(KeyCode.Backspace)))
                DeleteSelected();
        }

        private bool IsPointerOverUi()
        {
            if (EventSystem.current == null) return false;
            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                    if (EventSystem.current.IsPointerOverGameObject(Input.GetTouch(i).fingerId)) return true;
            }
            return EventSystem.current.IsPointerOverGameObject();
        }

        private void MovePointerToGround(Ray ray, bool create)
        {
            Plane plane = new Plane(Vector3.up, new Vector3(0, FloorY, 0));
            float distance;
            if (!plane.Raycast(ray, out distance)) return;
            Vector3 point = ray.GetPoint(distance);
            if (create) AddObstacleAt(point);
            else MoveSelected(point);
        }

        private void Spawn(ObstacleDefinition data)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Workshop Obstacle";
            go.transform.position = data.position;
            go.transform.localScale = data.scale;
            go.transform.rotation = Quaternion.Euler(0, data.rotation, 0);
            var renderer = go.GetComponent<Renderer>();
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            renderer.material = new Material(shader) { color = data.color };
            spawned.Add(go);
        }

        private void Select(int index)
        {
            if (selectedIndex >= 0 && selectedIndex < spawned.Count && spawned[selectedIndex])
                spawned[selectedIndex].GetComponent<Renderer>().material.color = items[selectedIndex].color;
            selectedIndex = index >= 0 && index < spawned.Count ? index : -1;
            if (selectedIndex >= 0 && spawned[selectedIndex])
                spawned[selectedIndex].GetComponent<Renderer>().material.color = Color.yellow;
        }

        public void MoveSelected(Vector3 groundPoint)
        {
            if (selectedIndex < 0 || selectedIndex >= items.Count) return;
            ObstacleDefinition data = items[selectedIndex];
            data.position = new Vector3(Mathf.Clamp(groundPoint.x, -5.5f, 5.5f),
                FloorY + data.scale.y * .5f, Mathf.Clamp(groundPoint.z, -2.7f, 2.7f));
            spawned[selectedIndex].transform.position = data.position;
        }

        public void RotateSelected(float degrees = 15f)
        {
            if (selectedIndex < 0 || selectedIndex >= items.Count) return;
            items[selectedIndex].rotation = (items[selectedIndex].rotation + degrees) % 360f;
            spawned[selectedIndex].transform.rotation = Quaternion.Euler(0, items[selectedIndex].rotation, 0);
        }

        public void ScaleSelected(float factor)
        {
            if (selectedIndex < 0 || selectedIndex >= items.Count || factor <= 0f) return;
            ObstacleDefinition data = items[selectedIndex];
            data.scale = new Vector3(
                Mathf.Clamp(data.scale.x * factor, .2f, 3f),
                Mathf.Clamp(data.scale.y * factor, .2f, 2.5f),
                Mathf.Clamp(data.scale.z * factor, .2f, 3f));
            data.position.y = FloorY + data.scale.y * .5f;
            spawned[selectedIndex].transform.localScale = data.scale;
            spawned[selectedIndex].transform.position = data.position;
        }

        public void DeleteSelected()
        {
            if (selectedIndex < 0 || selectedIndex >= spawned.Count) return;
            Destroy(spawned[selectedIndex]);
            spawned.RemoveAt(selectedIndex);
            items.RemoveAt(selectedIndex);
            selectedIndex = -1;
        }

        public void SaveMap()
        {
            WorkshopSave.Save("slot_" + selectedSlot, items);
        }

        public void LoadMap()
        {
            ClearMap();
            var saved = WorkshopSave.Load("slot_" + selectedSlot);
            if (saved == null) return;
            foreach (var item in saved)
            {
                if (item == null || items.Count >= 300) continue;
                items.Add(item);
                Spawn(item);
            }
        }

        public void ClearMap()
        {
            Select(-1);
            foreach (var go in spawned) if (go) Destroy(go);
            spawned.Clear();
            items.Clear();
        }
    }
}