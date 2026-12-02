using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories
{
    public class InMemoryBookRepository : IBookRepository
    {
        private readonly List<Book> _books =
        [
            new Book { Id = 1, Title = "Под игото", Author = "Иван Вазов", Image = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRWWNBz_cvfsBn-QtVbN6idQ5HWY2tHTZsKk0oHbHvlcA&s=10.jpg" },
            new Book { Id = 2, Title = "Малкият принц", Author = "Антоан дьо Сент Екзюпери", Image = "https://www.book.store.bg/lrgimg/2913/malkiat-princ.jpg" },
            new Book { Id = 3, Title = "Пипи Дългото чорапче", Author = "Астрид Линдгрен", Image = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQKmTBOzmvjeRn6zVaoT_uBdeh5gj5Jo8iuoMM7RDoOvRNA15vs2X767g9t&s=10" },
            new Book { Id = 4, Title = "Бай Ганьо", Author = "Алеко Константинов", Image = "https://bookshop.bg/backend_images_core/products/thumb-400/18601-18700/181892-b.jpg" },
            new Book { Id = 5, Title = "Немили-недраги", Author = "Иван Вазов", Image = "https://www.book.store.bg/lrgimg/168901/nemili-nedragi.jpg" },
            new Book { Id = 6, Title = "Том Сойер", Author = "Марк Твен", Image = "https://www.pan-bg.eu/files/img/375bacefc87bc547187b09412f639d4b_360x0f_COVER_TomSawyer_Lux%20copy.jpg" },
            new Book { Id = 7, Title = "Хари Потър и философският камък", Author = "Дж. К. Роулинг", Image = "https://cdn.ozone.bg/media/catalog/product/h/a/hari-potar-i-filosofskiyat-kamak-dvd_2.jpg" },
            new Book { Id = 8, Title = "Малки жени", Author = "Луиза Мей Олкът", Image = "https://www.ciela.com/media/catalog/product/cache/9a7ceae8a5abbd0253425b80f9ef99a5/m/a/malki-jeni-luisa-mey-olcot-ciela-9789542832393.jpg" },
            new Book { Id = 9, Title = "Островът на съкровищата", Author = "Робърт Луис Стивънсън", Image = "https://www.book.store.bg/lrgimg/560600844/ostrovyt-na-sykrovishtata.jpg" },
            new Book { Id = 10, Title = "Приключенията на Хъкълбери Фин", Author = "Марк Твен", Image = "https://cdn.ozone.bg/media/catalog/product/p/r/priklyucheniyata-na-hakalberi-fin-hermes.jpg"},
            new Book { Id = 11, Title = "Чичовци", Author = "Иван Вазов", Image = "https://hermesbooks.bg/media/catalog/product/c/h/chichovci_hrm_20200901160342.jpg"},
            new Book { Id = 12, Title = "Алиса в страната на чудесата", Author = "Луис Карол", Image = "https://cdn.ozone.bg/media/catalog/product/cache/1/image/9df78eab33525d08d6e5fb8d27136e95/a/l/6fc2037df684829e7a1f27f8b87bc40c/alisa-v-stranata-na-chudesata-kolibri--tvardi-koritsi-30.jpg" },
            new Book { Id = 13, Title = "Железният светилник", Author = "Димитър Талев", Image = "https://cdn.ozone.bg/media/catalog/product/cache/1/image/9df78eab33525d08d6e5fb8d27136e95/z/h/7e0a0223aebf0760d9c35b9f5755cdd8/zhelezniyat-svetilnik-meki-koritsi-30.jpg" },
            new Book { Id = 14, Title = "Дон Кихот", Author = "Мигел де Сервантес", Image = "https://www.book.store.bg/dcrimg/26457/don-kihot.jpg" },
            new Book { Id = 15, Title = "Бедният принц", Author = "Оскар Уайлд", Image = "https://m.media-amazon.com/images/I/71mBl2zH8XL._AC_UF894,1000_QL80_.jpg"}

        ];

        public IReadOnlyList<Book> GetAll()
        {
            return _books.AsReadOnly();
        }
        public Book? GetById(int id)
        {
            foreach (Book book in _books)
            {
               
                if (book.Id == id)
                {
                    
                    return book;
                }
            }

           
            return null;
        }
    }
    
}