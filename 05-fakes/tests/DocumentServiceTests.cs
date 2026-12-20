// TODO (задание):
// 1. Напиши InMemoryStorage — рабочую упрощённую реализацию IStorage
//    на Dictionary<string, string>. Это fake: он действительно хранит данные.
// 2. Протестируй DocumentService через fake:
//    - Publish + GetPublished возвращают контент;
//    - GetPublished для неизвестного ключа — null;
//    - Remove возвращает true/в зависимости от ключа;
//    - после Remove данные не загружаются.
// 3. Ответь на вопрос (в комментарии): чем fake отличается от stub?
