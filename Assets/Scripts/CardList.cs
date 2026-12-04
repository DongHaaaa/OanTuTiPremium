using System.Collections.Generic;
using UnityEngine;

public class CardList : MonoBehaviour
{
    public List<int> deck = new List<int>();

    private void Awake()
    {
        KhoiTaoDeck();
    }
    public void KhoiTaoDeck()
    {
        //Khởi tạo bài cơ bản
        AddCards(1, 10);  // Búa
        AddCards(2, 10);  // Kéo
        AddCards(3, 10);  // Bao
        AddCards(4, 2);   // Ta là bài vạn năng!
        //Khởi tạo bài phép
        AddCards(5, 3);   // Kẻ Cướp
        AddCards(6, 2);   // Tôi nhặt được HP
        AddCards(7, 1);   // Xáo bài!
        AddCards(8, 3);   // Phong ấn
        AddCards(9, 2);   // Thiên nhãn
        AddCards(10, 2);  // Tham Lam
        //Khởi tạo bài bẫy
        AddCards(11, 2);  // Tôi Có Khiên!
        AddCards(12, 2);  // Gậy ông đập lưng ông!
        AddCards(13, 2);  // Gấp đôi nỗi đau
        AddCards(14, 2);  // Ta là thần bài!
        AddCards(15, 2);  // Từ điển của ta không có từ "hòa"!
        AddCards(16, 1);  // Sống ở đời đừng tham lam
    }

    private void AddCards(int cardId, int soluong)
    {
        for (int i = 0; i < soluong; i++)
        {
            deck.Add(cardId);
        }
    }
}
