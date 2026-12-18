using UnityEngine;

public class ElementoDeServicio : MonoBehaviour
{
    public enum Categoria
    {
        Otro = 0,
        BanoQuimico = 1,
        FoodTruck = 2,
        PuestoMerchandising = 3
    }

    public Categoria categoria = Categoria.Otro;

    [Tooltip("Cuántas unidades representa este objeto. Un módulo de 3 cabinas va con 3.")]
    public int unidades = 1;
}
