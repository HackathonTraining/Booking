const AUTH_STORAGE_KEY = "stayfinder_auth";
const LANGUAGE_STORAGE_KEY = "stayfinder_language";

const translations = {
  en: {
    "meta.title": "StayFinder | Booking-style stays",

    "nav.stays": "Stays",
    "nav.flights": "Flights",
    "nav.cars": "Car rentals",
    "nav.attractions": "Attractions",
    "nav.admin": "Admin",
    "nav.language": "Language",
    "nav.listProperty": "List your property",

    "hero.eyebrow": "Find your next stay",
    "hero.title": "Book unique homes, hotels, and apartments worldwide",
    "hero.subtitle": "Explore handpicked places with flexible dates, clear pricing, and instant booking options.",

    "search.destination": "Destination",
    "search.destinationPlaceholder": "City or country",
    "search.checkIn": "Check-in",
    "search.checkOut": "Check-out",
    "search.guests": "Guests",
    "search.minPrice": "Min price",
    "search.maxPrice": "Max price",
    "search.instantBook": "Instant Book only",
    "search.searchButton": "Search",

    "trust.flexTitle": "Flexible cancellation",
    "trust.flexText": "Many stays offer free cancellation windows and transparent rules.",
    "trust.hostTitle": "Verified hosts",
    "trust.hostText": "Host profiles, ratings, and reviews help you book with confidence.",
    "trust.feeTitle": "No hidden fees",
    "trust.feeText": "Nightly rate, cleaning, and service charges shown before checkout.",

    "results.title": "Available stays",
    "results.loading": "Loading stays...",
    "results.sortBy": "Sort by",
    "results.viewDeal": "View deal",

    "sort.relevance": "Top picks",
    "sort.priceAsc": "Price (low to high)",
    "sort.priceDesc": "Price (high to low)",
    "sort.rating": "Rating",
    "sort.newest": "Newest",

    "pagination.previous": "Previous",
    "pagination.next": "Next",

    "details.back": "Back to search results",
    "details.about": "About this stay",
    "details.amenities": "Amenities",
    "details.host": "Meet your host",
    "details.reviews": "{count} review(s)",

    "booking.reserve": "Reserve this stay",
    "booking.specialRequests": "Special requests",
    "booking.specialRequestsPlaceholder": "Optional",
    "booking.bookNow": "Book now",
    "booking.payNow": "Pay now (Mock Gateway)",

    "auth.open": "Register / Sign in",
    "auth.logout": "Log out",
    "auth.title": "Welcome to StayFinder",
    "auth.signIn": "Sign in",
    "auth.register": "Register",
    "auth.email": "Email",
    "auth.password": "Password",
    "auth.firstName": "First name",
    "auth.lastName": "Last name",
    "auth.accountType": "Account type",
    "auth.createAccount": "Create account",

    "admin.title": "Admin Panel",
    "admin.subtitle": "Manage users, hosts, rooms, and platform details.",
    "admin.users": "Users",
    "admin.rooms": "Rooms / Listings",
    "admin.searchUsersPlaceholder": "Search users",
    "admin.userName": "Name",
    "admin.userEmail": "Email",
    "admin.userRole": "Role",
    "admin.userActive": "Active",
    "admin.actions": "Actions",
    "admin.roomTitle": "Title",
    "admin.roomLocation": "Location",
    "admin.roomHost": "Host",
    "admin.roomStatus": "Status",
    "admin.roomPrice": "Price",
    "admin.editListing": "Edit listing",
    "admin.description": "Description",
    "admin.propertyType": "Property type",
    "admin.country": "Country",
    "admin.city": "City",
    "admin.address": "Address",
    "admin.latitude": "Latitude",
    "admin.longitude": "Longitude",
    "admin.maxGuests": "Max guests",
    "admin.bedrooms": "Bedrooms",
    "admin.beds": "Beds",
    "admin.bathrooms": "Bathrooms",
    "admin.cleaningFee": "Cleaning fee",
    "admin.serviceFee": "Service fee",
    "admin.amenityIds": "Amenity IDs (comma separated)",
    "admin.amenityPlaceholder": "1,2,4,7",
    "admin.photos": "Photo URLs (one per line)",
    "admin.photosPlaceholder": "https://...",
    "admin.blocks": "Availability blocks (start,end,reason per line)",
    "admin.blocksPlaceholder": "2026-10-01,2026-10-05,Owner use",
    "admin.saveListing": "Save listing",
    "admin.dashboard.users": "Total users",
    "admin.dashboard.hosts": "Active hosts",
    "admin.dashboard.listings": "Listings",
    "admin.dashboard.revenue": "Paid revenue",
    "admin.action.edit": "Edit",
    "admin.action.activate": "Activate",
    "admin.action.deactivate": "Deactivate",
    "admin.action.deleteHost": "Delete host",
    "admin.confirmDeleteHost": "Delete host {name}? This removes their listings and related data.",
    "admin.loginRequired": "Please sign in as admin to open this page.",
    "admin.forbidden": "Only admin accounts can access this page.",
    "admin.saved": "Listing updated successfully.",

    "common.refresh": "Refresh",
    "common.yes": "Yes",
    "common.no": "No",

    "role.guest": "Guest",
    "role.host": "Host",
    "role.admin": "Admin",

    "status.draft": "Draft",
    "status.published": "Published",
    "status.suspended": "Suspended",
    "status.archived": "Archived",

    "meta.bedrooms": "{count} bd",
    "meta.beds": "{count} beds",
    "meta.guests": "{count} guests",
    "meta.night": "/ night",
    "meta.feesHost": "Fees {fees} · Host {host}",
    "meta.pageOf": "Page {page} of {total}",
    "meta.showingRange": "Showing {start}-{end} of {total} stays",
    "meta.noResults": "No properties matched your search.",

    "msg.loadFailListings": "We couldn't load listings right now. Please try again.",
    "msg.invalidDateRange": "Check-out date must be after check-in date.",
    "msg.invalidPriceRange": "Max price should be greater than or equal to min price.",
    "msg.welcomeBack": "Welcome back, {name}!",
    "msg.accountCreated": "Account created. You are signed in as {name}.",
    "msg.signedOut": "Signed out.",
    "msg.signInRequiredBooking": "Please sign in to continue with booking.",
    "msg.bookingCreated": "Booking {id} created. Status: {status}. Total {total}.",
    "msg.bookingCreatedHint": "Booking created successfully. Next step: payment.",
    "msg.paymentSuccess": "Payment successful. Transaction {reference}.",
    "msg.paymentAlready": "Payment already completed ({id}).",
    "msg.loadingDetails": "Loading stay details...",
    "msg.noAmenities": "No amenities listed",
    "msg.noData": "No data loaded",
    "msg.noStaysFound": "No stays found",
    "msg.tryFilters": "Try changing destination, dates, or price filters.",
    "msg.bookingCannotBeforeLoad": "Listing details are not loaded yet.",
    "msg.validGuestCount": "Please enter a valid guest count.",
    "msg.payCreateBookingFirst": "Create a booking first.",
    "msg.loginRequiredPayment": "Please sign in before payment.",
    "msg.adminDataLoadFail": "Unable to load admin data.",
    "msg.adminNoUsers": "No users found.",
    "msg.adminNoListings": "No listings found.",
    "msg.detailsNotFound": "This listing does not exist or is no longer available.",
    "msg.bookingFailed": "Booking failed.",
    "msg.bookingFailedCode": "Booking failed ({status}).",
    "msg.paymentFailed": "Payment failed.",
    "msg.paymentFailedCode": "Payment failed ({status}).",
    "msg.couldNotUpdateUserStatus": "Could not update user status.",
    "msg.couldNotDeleteHost": "Could not delete host.",
    "msg.actionFailed": "Action failed.",
    "msg.couldNotLoadListing": "Could not load listing.",
    "msg.listingIdMissing": "Listing id is missing.",
    "msg.atLeastOnePhotoRequired": "At least one photo URL is required.",
    "msg.fillRequiredFields": "Please fill all required fields.",
    "msg.invalidCoordinates": "Latitude/Longitude are invalid.",
    "msg.statusUpdateFailed": "Status update failed.",
    "msg.updateFailed": "Update failed.",
    "msg.enterEmailPassword": "Please enter email and password.",
    "msg.completeRequiredFields": "Please complete all required fields.",
    "msg.signInFailed": "Sign in failed.",
    "msg.registrationFailed": "Registration failed."
  },

  az: {
    "meta.title": "StayFinder | Booking tipli qonaqlamalar",
    "nav.stays": "Qonaqlama",
    "nav.flights": "Uçuşlar",
    "nav.cars": "Avtomobil icarəsi",
    "nav.attractions": "Attraksionlar",
    "nav.admin": "Admin",
    "nav.language": "Dil",
    "nav.listProperty": "Mülkünü yerləşdir",

    "hero.eyebrow": "Növbəti qonaqlamanı tap",
    "hero.title": "Dünyada unikal ev, otel və mənzilləri bron et",
    "hero.subtitle": "Çevik tarixlər, şəffaf qiymətlər və sürətli bron imkanları ilə uyğun məkanları kəşf et.",

    "search.destination": "İstiqamət",
    "search.destinationPlaceholder": "Şəhər və ya ölkə",
    "search.checkIn": "Giriş",
    "search.checkOut": "Çıxış",
    "search.guests": "Qonaq",
    "search.minPrice": "Min qiymət",
    "search.maxPrice": "Maks qiymət",
    "search.instantBook": "Yalnız sürətli bron",
    "search.searchButton": "Axtar",

    "trust.flexTitle": "Çevik ləğv",
    "trust.flexText": "Bir çox məkan pulsuz ləğv pəncərələri və şəffaf qaydalar təklif edir.",
    "trust.hostTitle": "Təsdiqlənmiş hostlar",
    "trust.hostText": "Host profilləri, reytinqlər və rəylər etibarlı seçim etməyə kömək edir.",
    "trust.feeTitle": "Gizli ödəniş yoxdur",
    "trust.feeText": "Gecəlik qiymət, təmizlik və xidmət xərcləri ödənişdən əvvəl göstərilir.",

    "results.title": "Mövcud qonaqlamalar",
    "results.loading": "Məlumat yüklənir...",
    "results.sortBy": "Sıralama",
    "results.viewDeal": "Ətraflı bax",

    "sort.relevance": "Ən uyğun",
    "sort.priceAsc": "Qiymət (artan)",
    "sort.priceDesc": "Qiymət (azalan)",
    "sort.rating": "Reytinq",
    "sort.newest": "Ən yeni",

    "pagination.previous": "Əvvəlki",
    "pagination.next": "Növbəti",

    "details.back": "Axtarış nəticələrinə qayıt",
    "details.about": "Bu məkan haqqında",
    "details.amenities": "İmkanlar",
    "details.host": "Ev sahibi",
    "details.reviews": "{count} rəy",

    "booking.reserve": "Bu məkanı bron et",
    "booking.specialRequests": "Xüsusi istəklər",
    "booking.specialRequestsPlaceholder": "İstəyə bağlı",
    "booking.bookNow": "İndi bron et",
    "booking.payNow": "İndi ödə (Mock Gateway)",

    "auth.open": "Qeydiyyat / Giriş",
    "auth.logout": "Çıxış",
    "auth.title": "StayFinder-ə xoş gəldin",
    "auth.signIn": "Daxil ol",
    "auth.register": "Qeydiyyat",
    "auth.email": "E-poçt",
    "auth.password": "Şifrə",
    "auth.firstName": "Ad",
    "auth.lastName": "Soyad",
    "auth.accountType": "Hesab növü",
    "auth.createAccount": "Hesab yarat",

    "admin.title": "Admin paneli",
    "admin.subtitle": "İstifadəçiləri, hostları, otaqları və platforma detallarını idarə et.",
    "admin.users": "İstifadəçilər",
    "admin.rooms": "Otaqlar / Elanlar",
    "admin.searchUsersPlaceholder": "İstifadəçi axtar",
    "admin.userName": "Ad",
    "admin.userEmail": "E-poçt",
    "admin.userRole": "Rol",
    "admin.userActive": "Aktiv",
    "admin.actions": "Əməliyyat",
    "admin.roomTitle": "Başlıq",
    "admin.roomLocation": "Məkan",
    "admin.roomHost": "Host",
    "admin.roomStatus": "Status",
    "admin.roomPrice": "Qiymət",
    "admin.editListing": "Elanı redaktə et",
    "admin.description": "Təsvir",
    "admin.propertyType": "Mülk növü",
    "admin.country": "Ölkə",
    "admin.city": "Şəhər",
    "admin.address": "Ünvan",
    "admin.latitude": "Enlik",
    "admin.longitude": "Uzunluq",
    "admin.maxGuests": "Maksimum qonaq",
    "admin.bedrooms": "Yataq otaqları",
    "admin.beds": "Çarpayılar",
    "admin.bathrooms": "Hamam otaqları",
    "admin.cleaningFee": "Təmizlik haqqı",
    "admin.serviceFee": "Xidmət haqqı",
    "admin.amenityIds": "İmkan ID-ləri (vergüllə)",
    "admin.amenityPlaceholder": "1,2,4,7",
    "admin.photos": "Şəkil URL-ləri (hər sətirdə bir)",
    "admin.photosPlaceholder": "https://...",
    "admin.blocks": "Məşğulluq blokları (başlanğıc,son, səbəb)",
    "admin.blocksPlaceholder": "2026-10-01,2026-10-05,Sahib istifadə edir",
    "admin.saveListing": "Yadda saxla",
    "admin.dashboard.users": "Ümumi istifadəçi",
    "admin.dashboard.hosts": "Aktiv hostlar",
    "admin.dashboard.listings": "Elanlar",
    "admin.dashboard.revenue": "Ödənilmiş gəlir",
    "admin.action.edit": "Redaktə",
    "admin.action.activate": "Aktiv et",
    "admin.action.deactivate": "Deaktiv et",
    "admin.action.deleteHost": "Hostu sil",
    "admin.confirmDeleteHost": "{name} hostunu silmək istəyirsən? Bu əməliyyat aid elanları və məlumatları siləcək.",
    "admin.loginRequired": "Bu səhifə üçün admin kimi daxil ol.",
    "admin.forbidden": "Bu səhifəyə yalnız admin daxil ola bilər.",
    "admin.saved": "Elan uğurla yeniləndi.",

    "common.refresh": "Yenilə",
    "common.yes": "Bəli",
    "common.no": "Xeyr",

    "role.guest": "Qonaq",
    "role.host": "Host",
    "role.admin": "Admin",

    "status.draft": "Qaralama",
    "status.published": "Yayımlanıb",
    "status.suspended": "Dayandırılıb",
    "status.archived": "Arxiv",

    "meta.bedrooms": "{count} otaq",
    "meta.beds": "{count} çarpayı",
    "meta.guests": "{count} qonaq",
    "meta.night": "/ gecə",
    "meta.pageOf": "Səhifə {page}/{total}",
    "meta.feesHost": "Xərclər {fees} · Host {host}",
    "meta.showingRange": "{total} qonaqlamadan {start}-{end} göstərilir",
    "meta.noResults": "Axtarışa uyğun məkan tapılmadı.",

    "msg.loadFailListings": "Elanları yükləmək mümkün olmadı. Yenidən cəhd et.",
    "msg.invalidDateRange": "Çıxış tarixi giriş tarixindən sonra olmalıdır.",
    "msg.invalidPriceRange": "Maksimum qiymət minimumdan kiçik ola bilməz.",
    "msg.welcomeBack": "Xoş gəldin, {name}!",
    "msg.accountCreated": "Hesab yaradıldı. {name} kimi daxil oldun.",
    "msg.signedOut": "Çıxış edildi.",
    "msg.signInRequiredBooking": "Bron üçün daxil ol.",
    "msg.bookingCreated": "Bron {id} yaradıldı. Status: {status}. Cəmi {total}.",
    "msg.bookingCreatedHint": "Bron yaradıldı. Növbəti addım: ödəniş.",
    "msg.paymentSuccess": "Ödəniş uğurludur. Tranzaksiya {reference}.",
    "msg.paymentAlready": "Ödəniş artıq tamamlanıb ({id}).",
    "msg.loadingDetails": "Məkan məlumatları yüklənir...",
    "msg.noAmenities": "İmkanlar göstərilməyib",
    "msg.noData": "Məlumat yoxdur",
    "msg.noStaysFound": "Qonaqlama tapılmadı",
    "msg.tryFilters": "İstiqaməti, tarixləri və ya qiymət filtrlərini dəyiş.",
    "msg.bookingCannotBeforeLoad": "Məkan detalları hələ yüklənməyib.",
    "msg.validGuestCount": "Düzgün qonaq sayı daxil et.",
    "msg.payCreateBookingFirst": "Əvvəlcə bron yarat.",
    "msg.loginRequiredPayment": "Ödənişdən əvvəl daxil ol.",
    "msg.adminDataLoadFail": "Admin məlumatlarını yükləmək mümkün olmadı.",
    "msg.adminNoUsers": "İstifadəçi tapılmadı.",
    "msg.adminNoListings": "Elan tapılmadı.",
    "msg.detailsNotFound": "Bu elan tapılmadı və ya artıq aktiv deyil.",
    "msg.bookingFailed": "Bron alınmadı.",
    "msg.bookingFailedCode": "Bron alınmadı ({status}).",
    "msg.paymentFailed": "Ödəniş alınmadı.",
    "msg.paymentFailedCode": "Ödəniş alınmadı ({status}).",
    "msg.couldNotUpdateUserStatus": "İstifadəçi statusu yenilənmədi.",
    "msg.couldNotDeleteHost": "Host silinmədi.",
    "msg.actionFailed": "Əməliyyat uğursuz oldu.",
    "msg.couldNotLoadListing": "Elan yüklənmədi.",
    "msg.listingIdMissing": "Elan ID-si yoxdur.",
    "msg.atLeastOnePhotoRequired": "Ən azı bir şəkil URL-i tələb olunur.",
    "msg.fillRequiredFields": "Zəhmət olmasa bütün vacib sahələri doldur.",
    "msg.invalidCoordinates": "Enlik və uzunluq düzgün deyil.",
    "msg.statusUpdateFailed": "Status yenilənmədi.",
    "msg.updateFailed": "Yeniləmə uğursuz oldu.",
    "msg.enterEmailPassword": "E-poçt və şifrəni daxil et.",
    "msg.completeRequiredFields": "Zəhmət olmasa bütün vacib sahələri doldur.",
    "msg.signInFailed": "Giriş uğursuz oldu.",
    "msg.registrationFailed": "Qeydiyyat uğursuz oldu."
  },

  ru: {
    "meta.title": "StayFinder | Бронирование жилья",
    "nav.stays": "Проживание",
    "nav.flights": "Авиабилеты",
    "nav.cars": "Аренда авто",
    "nav.attractions": "Развлечения",
    "nav.admin": "Админ",
    "nav.language": "Язык",
    "nav.listProperty": "Сдать жилье",

    "hero.eyebrow": "Найдите следующее проживание",
    "hero.title": "Бронируйте уникальные дома, отели и апартаменты по всему миру",
    "hero.subtitle": "Гибкие даты, прозрачные цены и быстрый процесс бронирования.",

    "search.destination": "Направление",
    "search.destinationPlaceholder": "Город или страна",
    "search.checkIn": "Заезд",
    "search.checkOut": "Выезд",
    "search.guests": "Гости",
    "search.minPrice": "Мин. цена",
    "search.maxPrice": "Макс. цена",
    "search.instantBook": "Только мгновенное бронирование",
    "search.searchButton": "Найти",

    "trust.flexTitle": "Гибкая отмена",
    "trust.flexText": "Многие варианты предлагают бесплатную отмену и прозрачные правила.",
    "trust.hostTitle": "Проверенные хосты",
    "trust.hostText": "Профили хостов, рейтинги и отзывы помогают бронировать увереннее.",
    "trust.feeTitle": "Без скрытых комиссий",
    "trust.feeText": "Цена за ночь, уборка и сервисные сборы видны до оплаты.",

    "results.title": "Доступные варианты",
    "results.loading": "Загрузка вариантов...",
    "results.sortBy": "Сортировка",
    "results.viewDeal": "Подробнее",

    "sort.relevance": "Лучшие варианты",
    "sort.priceAsc": "Цена (по возрастанию)",
    "sort.priceDesc": "Цена (по убыванию)",
    "sort.rating": "Рейтинг",
    "sort.newest": "Новые",

    "pagination.previous": "Назад",
    "pagination.next": "Вперед",

    "details.back": "Назад к результатам",
    "details.about": "О жилье",
    "details.amenities": "Удобства",
    "details.host": "О хозяине",
    "details.reviews": "Отзывов: {count}",

    "booking.reserve": "Забронировать",
    "booking.specialRequests": "Особые пожелания",
    "booking.specialRequestsPlaceholder": "Необязательно",
    "booking.bookNow": "Забронировать",
    "booking.payNow": "Оплатить (Mock Gateway)",

    "auth.open": "Регистрация / Вход",
    "auth.logout": "Выйти",
    "auth.title": "Добро пожаловать в StayFinder",
    "auth.signIn": "Войти",
    "auth.register": "Регистрация",
    "auth.email": "Email",
    "auth.password": "Пароль",
    "auth.firstName": "Имя",
    "auth.lastName": "Фамилия",
    "auth.accountType": "Тип аккаунта",
    "auth.createAccount": "Создать аккаунт",

    "admin.title": "Админ-панель",
    "admin.subtitle": "Управление пользователями, хостами, комнатами и настройками сайта.",
    "admin.users": "Пользователи",
    "admin.rooms": "Комнаты / Объявления",
    "admin.searchUsersPlaceholder": "Поиск пользователей",
    "admin.userName": "Имя",
    "admin.userEmail": "Email",
    "admin.userRole": "Роль",
    "admin.userActive": "Активен",
    "admin.actions": "Действия",
    "admin.roomTitle": "Название",
    "admin.roomLocation": "Локация",
    "admin.roomHost": "Хост",
    "admin.roomStatus": "Статус",
    "admin.roomPrice": "Цена",
    "admin.editListing": "Редактировать объявление",
    "admin.description": "Описание",
    "admin.propertyType": "Тип жилья",
    "admin.country": "Страна",
    "admin.city": "Город",
    "admin.address": "Адрес",
    "admin.latitude": "Широта",
    "admin.longitude": "Долгота",
    "admin.maxGuests": "Макс. гостей",
    "admin.bedrooms": "Спальни",
    "admin.beds": "Кровати",
    "admin.bathrooms": "Ванные",
    "admin.cleaningFee": "Сбор за уборку",
    "admin.serviceFee": "Сервисный сбор",
    "admin.amenityIds": "ID удобств (через запятую)",
    "admin.amenityPlaceholder": "1,2,4,7",
    "admin.photos": "URL фото (по одному в строке)",
    "admin.photosPlaceholder": "https://...",
    "admin.blocks": "Блоки недоступности (start,end,reason на строку)",
    "admin.blocksPlaceholder": "2026-10-01,2026-10-05,Использование владельцем",
    "admin.saveListing": "Сохранить",
    "admin.dashboard.users": "Всего пользователей",
    "admin.dashboard.hosts": "Активные хосты",
    "admin.dashboard.listings": "Объявления",
    "admin.dashboard.revenue": "Оплаченная выручка",
    "admin.action.edit": "Изменить",
    "admin.action.activate": "Активировать",
    "admin.action.deactivate": "Отключить",
    "admin.action.deleteHost": "Удалить хоста",
    "admin.confirmDeleteHost": "Удалить хоста {name}? Это удалит его объявления и связанные данные.",
    "admin.loginRequired": "Войдите как администратор, чтобы открыть страницу.",
    "admin.forbidden": "Доступ только для администраторов.",
    "admin.saved": "Объявление успешно обновлено.",

    "common.refresh": "Обновить",
    "common.yes": "Да",
    "common.no": "Нет",

    "role.guest": "Гость",
    "role.host": "Хост",
    "role.admin": "Админ",

    "status.draft": "Черновик",
    "status.published": "Опубликован",
    "status.suspended": "Приостановлен",
    "status.archived": "Архив",

    "meta.bedrooms": "{count} спальни",
    "meta.beds": "{count} кровати",
    "meta.guests": "{count} гостей",
    "meta.night": "/ ночь",
    "meta.pageOf": "Страница {page} из {total}",
    "meta.feesHost": "Сборы {fees} · Хост {host}",
    "meta.showingRange": "Показано {start}-{end} из {total} вариантов",
    "meta.noResults": "По вашему запросу ничего не найдено.",

    "msg.loadFailListings": "Не удалось загрузить объявления. Попробуйте снова.",
    "msg.invalidDateRange": "Дата выезда должна быть позже даты заезда.",
    "msg.invalidPriceRange": "Максимальная цена должна быть больше или равна минимальной.",
    "msg.welcomeBack": "С возвращением, {name}!",
    "msg.accountCreated": "Аккаунт создан. Вы вошли как {name}.",
    "msg.signedOut": "Вы вышли из аккаунта.",
    "msg.signInRequiredBooking": "Войдите, чтобы продолжить бронирование.",
    "msg.bookingCreated": "Бронирование {id} создано. Статус: {status}. Итого {total}.",
    "msg.bookingCreatedHint": "Бронирование создано. Следующий шаг: оплата.",
    "msg.paymentSuccess": "Оплата прошла успешно. Транзакция {reference}.",
    "msg.paymentAlready": "Оплата уже завершена ({id}).",
    "msg.loadingDetails": "Загрузка данных жилья...",
    "msg.noAmenities": "Удобства не указаны",
    "msg.noData": "Данные не загружены",
    "msg.noStaysFound": "Варианты не найдены",
    "msg.tryFilters": "Измените направление, даты или ценовые фильтры.",
    "msg.bookingCannotBeforeLoad": "Данные объявления еще не загружены.",
    "msg.validGuestCount": "Введите корректное число гостей.",
    "msg.payCreateBookingFirst": "Сначала создайте бронирование.",
    "msg.loginRequiredPayment": "Войдите перед оплатой.",
    "msg.adminDataLoadFail": "Не удалось загрузить данные админ-панели.",
    "msg.adminNoUsers": "Пользователи не найдены.",
    "msg.adminNoListings": "Объявления не найдены.",
    "msg.detailsNotFound": "Объявление не найдено или недоступно.",
    "msg.bookingFailed": "Бронирование не выполнено.",
    "msg.bookingFailedCode": "Бронирование не выполнено ({status}).",
    "msg.paymentFailed": "Оплата не выполнена.",
    "msg.paymentFailedCode": "Оплата не выполнена ({status}).",
    "msg.couldNotUpdateUserStatus": "Не удалось обновить статус пользователя.",
    "msg.couldNotDeleteHost": "Не удалось удалить хоста.",
    "msg.actionFailed": "Действие не выполнено.",
    "msg.couldNotLoadListing": "Не удалось загрузить объявление.",
    "msg.listingIdMissing": "Отсутствует id объявления.",
    "msg.atLeastOnePhotoRequired": "Требуется хотя бы один URL фотографии.",
    "msg.fillRequiredFields": "Заполните все обязательные поля.",
    "msg.invalidCoordinates": "Некорректные широта/долгота.",
    "msg.statusUpdateFailed": "Не удалось обновить статус.",
    "msg.updateFailed": "Обновление не выполнено.",
    "msg.enterEmailPassword": "Введите email и пароль.",
    "msg.completeRequiredFields": "Заполните все обязательные поля.",
    "msg.signInFailed": "Ошибка входа.",
    "msg.registrationFailed": "Ошибка регистрации."
  }
};

const state = {
  page: 1,
  pageSize: 12,
  totalPages: 1,
  totalCount: 0,
  loading: false,
  homeLoaded: false,
  auth: loadAuthState(),
  language: loadLanguageState(),

  homeListings: [],
  currentListing: null,
  pendingBooking: null,

  adminDashboard: null,
  adminUsers: [],
  adminListings: [],
  amenities: [],
  editingListingStatus: null
};

const elements = {
  navHomeLink: document.getElementById("navHomeLink"),
  navAdminLink: document.getElementById("navAdminLink"),
  languageSelect: document.getElementById("languageSelect"),

  homeView: document.getElementById("homeView"),
  detailsView: document.getElementById("detailsView"),
  adminView: document.getElementById("adminView"),

  searchForm: document.getElementById("searchForm"),
  destinationInput: document.getElementById("destinationInput"),
  checkInInput: document.getElementById("checkInInput"),
  checkOutInput: document.getElementById("checkOutInput"),
  guestsInput: document.getElementById("guestsInput"),
  minPriceInput: document.getElementById("minPriceInput"),
  maxPriceInput: document.getElementById("maxPriceInput"),
  instantBookInput: document.getElementById("instantBookInput"),
  sortSelect: document.getElementById("sortSelect"),

  formMessage: document.getElementById("formMessage"),
  resultsMeta: document.getElementById("resultsMeta"),
  statusBanner: document.getElementById("statusBanner"),
  listingGrid: document.getElementById("listingGrid"),
  listingCardTemplate: document.getElementById("listingCardTemplate"),

  pagination: document.getElementById("pagination"),
  prevPageBtn: document.getElementById("prevPageBtn"),
  nextPageBtn: document.getElementById("nextPageBtn"),
  pageLabel: document.getElementById("pageLabel"),
  quickChips: document.querySelectorAll(".chip[data-destination]"),

  openAuthBtn: document.getElementById("openAuthBtn"),
  userMenu: document.getElementById("userMenu"),
  userBadge: document.getElementById("userBadge"),
  logoutBtn: document.getElementById("logoutBtn"),

  authModal: document.getElementById("authModal"),
  closeAuthBtn: document.getElementById("closeAuthBtn"),
  loginTabBtn: document.getElementById("loginTabBtn"),
  registerTabBtn: document.getElementById("registerTabBtn"),
  loginForm: document.getElementById("loginForm"),
  registerForm: document.getElementById("registerForm"),
  loginEmailInput: document.getElementById("loginEmailInput"),
  loginPasswordInput: document.getElementById("loginPasswordInput"),
  registerFirstNameInput: document.getElementById("registerFirstNameInput"),
  registerLastNameInput: document.getElementById("registerLastNameInput"),
  registerEmailInput: document.getElementById("registerEmailInput"),
  registerPasswordInput: document.getElementById("registerPasswordInput"),
  registerRoleInput: document.getElementById("registerRoleInput"),
  authMessage: document.getElementById("authMessage"),

  backToResultsBtn: document.getElementById("backToResultsBtn"),
  detailsStatusBanner: document.getElementById("detailsStatusBanner"),
  detailsContent: document.getElementById("detailsContent"),
  detailsLocation: document.getElementById("detailsLocation"),
  detailsTitle: document.getElementById("detailsTitle"),
  detailsRatingValue: document.getElementById("detailsRatingValue"),
  detailsReviewCount: document.getElementById("detailsReviewCount"),
  detailsDescription: document.getElementById("detailsDescription"),
  detailsQuickMeta: document.getElementById("detailsQuickMeta"),
  detailsAmenities: document.getElementById("detailsAmenities"),
  detailsHostName: document.getElementById("detailsHostName"),
  detailsHostBio: document.getElementById("detailsHostBio"),
  detailsPriceLine: document.getElementById("detailsPriceLine"),
  detailsFeesLine: document.getElementById("detailsFeesLine"),
  detailsGallery: document.getElementById("detailsGallery"),

  bookingForm: document.getElementById("bookingForm"),
  detailsCheckInInput: document.getElementById("detailsCheckInInput"),
  detailsCheckOutInput: document.getElementById("detailsCheckOutInput"),
  detailsGuestsInput: document.getElementById("detailsGuestsInput"),
  specialRequestsInput: document.getElementById("specialRequestsInput"),
  bookingFormMessage: document.getElementById("bookingFormMessage"),
  bookingSuccessCard: document.getElementById("bookingSuccessCard"),
  bookingSummary: document.getElementById("bookingSummary"),
  payNowBtn: document.getElementById("payNowBtn"),
  paymentMessage: document.getElementById("paymentMessage"),

  adminSubtitle: document.getElementById("adminSubtitle"),
  adminStatusBanner: document.getElementById("adminStatusBanner"),
  adminDashboardGrid: document.getElementById("adminDashboardGrid"),
  adminUserSearchInput: document.getElementById("adminUserSearchInput"),
  adminUsersBody: document.getElementById("adminUsersBody"),
  adminListingsBody: document.getElementById("adminListingsBody"),
  refreshAdminUsersBtn: document.getElementById("refreshAdminUsersBtn"),
  refreshAdminListingsBtn: document.getElementById("refreshAdminListingsBtn"),

  listingEditModal: document.getElementById("listingEditModal"),
  closeListingEditBtn: document.getElementById("closeListingEditBtn"),
  listingEditForm: document.getElementById("listingEditForm"),
  listingEditMessage: document.getElementById("listingEditMessage"),
  amenitiesHint: document.getElementById("amenitiesHint"),

  editListingIdInput: document.getElementById("editListingIdInput"),
  editTitleInput: document.getElementById("editTitleInput"),
  editDescriptionInput: document.getElementById("editDescriptionInput"),
  editPropertyTypeInput: document.getElementById("editPropertyTypeInput"),
  editStatusSelect: document.getElementById("editStatusSelect"),
  editCountryInput: document.getElementById("editCountryInput"),
  editCityInput: document.getElementById("editCityInput"),
  editAddressInput: document.getElementById("editAddressInput"),
  editLatitudeInput: document.getElementById("editLatitudeInput"),
  editLongitudeInput: document.getElementById("editLongitudeInput"),
  editMaxGuestsInput: document.getElementById("editMaxGuestsInput"),
  editBedroomsInput: document.getElementById("editBedroomsInput"),
  editBedsInput: document.getElementById("editBedsInput"),
  editBathroomsInput: document.getElementById("editBathroomsInput"),
  editPriceInput: document.getElementById("editPriceInput"),
  editCleaningFeeInput: document.getElementById("editCleaningFeeInput"),
  editServiceFeeInput: document.getElementById("editServiceFeeInput"),
  editInstantBookInput: document.getElementById("editInstantBookInput"),
  editAmenityIdsInput: document.getElementById("editAmenityIdsInput"),
  editPhotoUrlsInput: document.getElementById("editPhotoUrlsInput"),
  editAvailabilityInput: document.getElementById("editAvailabilityInput")
};

initializeApp();

function initializeApp() {
  elements.languageSelect.value = state.language;
  initializeDates();
  bindEvents();
  applyTranslations();
  updateAuthUI();
  handleRoute();
}

function bindEvents() {
  window.addEventListener("popstate", handleRoute);

  elements.navHomeLink.addEventListener("click", (event) => {
    event.preventDefault();
    navigateTo("/");
  });

  elements.navAdminLink.addEventListener("click", (event) => {
    event.preventDefault();
    navigateTo("/admin");
  });

  elements.languageSelect.addEventListener("change", () => {
    setLanguage(elements.languageSelect.value);
  });

  elements.searchForm.addEventListener("submit", (event) => {
    event.preventDefault();
    state.page = 1;
    loadListings();
  });

  elements.sortSelect.addEventListener("change", () => {
    state.page = 1;
    loadListings();
  });

  elements.prevPageBtn.addEventListener("click", () => {
    if (state.page <= 1) {
      return;
    }

    state.page -= 1;
    loadListings();
  });

  elements.nextPageBtn.addEventListener("click", () => {
    if (state.page >= state.totalPages) {
      return;
    }

    state.page += 1;
    loadListings();
  });

  elements.quickChips.forEach((chip) => {
    chip.addEventListener("click", () => {
      elements.destinationInput.value = chip.dataset.destination ?? "";
      state.page = 1;
      loadListings();
    });
  });

  elements.checkInInput.addEventListener("change", () => {
    alignCheckoutDate(elements.checkInInput, elements.checkOutInput);
  });

  elements.listingGrid.addEventListener("click", (event) => {
    const target = event.target;
    if (!(target instanceof HTMLElement)) {
      return;
    }

    const actionButton = target.closest(".js-open-details");
    if (!(actionButton instanceof HTMLElement)) {
      return;
    }

    const listingId = actionButton.dataset.listingId;
    if (!listingId) {
      return;
    }

    navigateTo(`/listing/${listingId}`);
  });

  elements.openAuthBtn.addEventListener("click", () => openAuthModal("login"));
  elements.logoutBtn.addEventListener("click", handleLogout);

  elements.closeAuthBtn.addEventListener("click", closeAuthModal);
  elements.authModal.addEventListener("click", (event) => {
    const target = event.target;
    if (!(target instanceof HTMLElement)) {
      return;
    }

    if (target.dataset.closeAuth !== undefined) {
      closeAuthModal();
    }
  });

  elements.loginTabBtn.addEventListener("click", () => setAuthTab("login"));
  elements.registerTabBtn.addEventListener("click", () => setAuthTab("register"));

  elements.loginForm.addEventListener("submit", handleLoginSubmit);
  elements.registerForm.addEventListener("submit", handleRegisterSubmit);

  elements.backToResultsBtn.addEventListener("click", () => navigateTo("/"));

  elements.detailsCheckInInput.addEventListener("change", () => {
    alignCheckoutDate(elements.detailsCheckInInput, elements.detailsCheckOutInput);
  });

  elements.bookingForm.addEventListener("submit", handleBookingSubmit);
  elements.payNowBtn.addEventListener("click", handlePayNow);

  elements.refreshAdminUsersBtn.addEventListener("click", () => loadAdminData(true));
  elements.refreshAdminListingsBtn.addEventListener("click", () => loadAdminData(true));

  elements.adminUserSearchInput.addEventListener("input", renderAdminUsersTable);

  elements.adminUsersBody.addEventListener("click", handleAdminUsersActions);
  elements.adminListingsBody.addEventListener("click", handleAdminListingsActions);

  elements.closeListingEditBtn.addEventListener("click", closeListingEditModal);

  elements.listingEditModal.addEventListener("click", (event) => {
    const target = event.target;
    if (!(target instanceof HTMLElement)) {
      return;
    }

    if (target.dataset.closeEdit !== undefined) {
      closeListingEditModal();
    }
  });

  elements.listingEditForm.addEventListener("submit", handleSaveListingEdit);
}

function handleRoute() {
  const route = parseRoute(window.location.pathname);

  if (route.view === "details") {
    showDetailsView();
    updateNavActive("details");
    loadListingDetails(route.listingId);
    return;
  }

  if (route.view === "admin") {
    showAdminView();
    updateNavActive("admin");
    return;
  }

  showHomeView();
  updateNavActive("home");

  if (!state.homeLoaded) {
    loadListings();
  } else {
    renderListingCards(state.homeListings);
    updateResultsMeta();
    updatePagination();
  }
}

function parseRoute(pathname) {
  const normalizedPath = pathname.replace(/\/+$/, "") || "/";
  const detailsMatch = normalizedPath.match(/^\/listing\/([0-9a-fA-F-]{36})$/);

  if (detailsMatch) {
    return {
      view: "details",
      listingId: detailsMatch[1]
    };
  }

  if (normalizedPath === "/admin") {
    return { view: "admin" };
  }

  return { view: "home" };
}

function navigateTo(path) {
  if (window.location.pathname === path) {
    return;
  }

  history.pushState({}, "", path);
  handleRoute();
}

function showHomeView() {
  elements.homeView.hidden = false;
  elements.detailsView.hidden = true;
  elements.adminView.hidden = true;
}

function showDetailsView() {
  elements.homeView.hidden = true;
  elements.detailsView.hidden = false;
  elements.adminView.hidden = true;
}

function showAdminView() {
  elements.homeView.hidden = true;
  elements.detailsView.hidden = true;
  elements.adminView.hidden = false;

  if (!state.auth?.token) {
    configureStatusBanner(elements.adminStatusBanner, t("admin.loginRequired"), true);
    openAuthModal("login", t("admin.loginRequired"));
    return;
  }

  if (!isCurrentUserAdmin()) {
    configureStatusBanner(elements.adminStatusBanner, t("admin.forbidden"), true);
    return;
  }

  elements.adminStatusBanner.hidden = true;
  loadAdminData();
}

function updateNavActive(view) {
  elements.navHomeLink.classList.toggle("active", view !== "admin");
  elements.navAdminLink.classList.toggle("active", view === "admin");
}

function initializeDates() {
  const tomorrow = addDays(new Date(), 1);
  const threeDaysLater = addDays(new Date(), 4);

  elements.checkInInput.min = toDateInputValue(tomorrow);
  elements.checkOutInput.min = toDateInputValue(threeDaysLater);

  elements.checkInInput.value = toDateInputValue(tomorrow);
  elements.checkOutInput.value = toDateInputValue(threeDaysLater);
}

async function loadListings() {
  if (state.loading) {
    return;
  }

  clearHomeMessages();

  const validationError = validateSearchForm();
  if (validationError) {
    showHomeFormMessage(validationError);
    return;
  }

  state.loading = true;
  renderLoadingState();

  try {
    const params = createListingQueryParams();
    const { response, data } = await requestJson(`/api/listings?${params.toString()}`);

    if (!response.ok) {
      throw new Error(extractError(data, t("msg.loadFailListings")));
    }

    state.totalPages = Math.max(1, data.totalPages || 1);
    state.totalCount = data.totalCount || 0;
    state.homeListings = data.items || [];
    state.homeLoaded = true;

    renderListingCards(state.homeListings);
    updateResultsMeta();
    updatePagination();
  } catch (error) {
    showHomeStatus(error instanceof Error ? error.message : t("msg.loadFailListings"), true);
    elements.listingGrid.innerHTML = "";
    elements.resultsMeta.textContent = t("msg.noData");
    elements.pagination.hidden = true;
  } finally {
    state.loading = false;
  }
}

function createListingQueryParams() {
  const params = new URLSearchParams();
  const destination = elements.destinationInput.value.trim();

  if (destination) {
    params.set("city", destination);
  }

  if (elements.checkInInput.value) {
    params.set("checkInDate", elements.checkInInput.value);
  }

  if (elements.checkOutInput.value) {
    params.set("checkOutDate", elements.checkOutInput.value);
  }

  const guests = Number.parseInt(elements.guestsInput.value, 10);
  if (!Number.isNaN(guests) && guests > 0) {
    params.set("guestsCount", String(guests));
  }

  const minPrice = Number.parseInt(elements.minPriceInput.value, 10);
  if (!Number.isNaN(minPrice) && minPrice >= 0) {
    params.set("minPricePerNight", String(minPrice));
  }

  const maxPrice = Number.parseInt(elements.maxPriceInput.value, 10);
  if (!Number.isNaN(maxPrice) && maxPrice >= 0) {
    params.set("maxPricePerNight", String(maxPrice));
  }

  if (elements.instantBookInput.checked) {
    params.set("instantBook", "true");
  }

  const sortMapping = getSortMapping(elements.sortSelect.value);
  params.set("sortBy", sortMapping.sortBy);
  params.set("descending", String(sortMapping.descending));

  params.set("page", String(state.page));
  params.set("pageSize", String(state.pageSize));

  return params;
}

function getSortMapping(value) {
  switch (value) {
    case "price_asc":
      return { sortBy: "price", descending: false };
    case "price_desc":
      return { sortBy: "price", descending: true };
    case "rating_desc":
      return { sortBy: "rating", descending: true };
    case "newest_desc":
      return { sortBy: "newest", descending: true };
    default:
      return { sortBy: "relevance", descending: false };
  }
}

function renderListingCards(items) {
  elements.listingGrid.innerHTML = "";

  if (items.length === 0) {
    const emptyCard = document.createElement("article");
    emptyCard.className = "listing-card";
    emptyCard.innerHTML = `
      <div class="listing-body" style="grid-row: 1 / span 2; align-content: center; text-align: center;">
        <h3 style="margin: 0;">${t("msg.noStaysFound")}</h3>
        <p style="margin: 0.45rem 0 0; color: var(--text-500);">${t("msg.tryFilters")}</p>
      </div>
    `;
    elements.listingGrid.appendChild(emptyCard);
    return;
  }

  for (const listing of items) {
    const node = elements.listingCardTemplate.content.cloneNode(true);

    const imageEl = node.querySelector(".listing-media");
    const instantTag = node.querySelector(".instant-tag");
    const cityEl = node.querySelector(".listing-city");
    const ratingEl = node.querySelector(".rating-value");
    const titleEl = node.querySelector(".listing-title");
    const descriptionEl = node.querySelector(".listing-description");
    const metaList = node.querySelector(".meta-list");
    const priceLine = node.querySelector(".price-line");
    const feeLine = node.querySelector(".fee-line");
    const viewButton = node.querySelector(".js-open-details");

    const primaryPhoto = listing.photos?.[0]?.url ?? placeholderImageUrl();

    imageEl.src = primaryPhoto;
    imageEl.alt = `${listing.title} photo`;

    if (listing.instantBook) {
      instantTag.hidden = false;
      instantTag.textContent = t("search.instantBook");
    }

    cityEl.textContent = `${listing.city}, ${listing.country}`;
    ratingEl.textContent = Number(listing.averageRating || 0).toFixed(1);
    titleEl.textContent = listing.title;
    descriptionEl.textContent = clampText(listing.description, 120);

    const pills = [
      `${listing.propertyType}`,
      t("meta.bedrooms", { count: listing.bedrooms }),
      t("meta.beds", { count: listing.beds }),
      t("meta.guests", { count: listing.maxGuests })
    ];

    for (const amenity of (listing.amenities || []).slice(0, 2)) {
      pills.push(amenity.name);
    }

    renderPills(metaList, pills);

    const nightlyPrice = formatUsd(listing.pricePerNight);
    const totalFees = Number(listing.cleaningFee || 0) + Number(listing.serviceFee || 0);

    priceLine.textContent = `${nightlyPrice} ${t("meta.night")}`;
    feeLine.textContent = t("meta.feesHost", {
      fees: formatUsd(totalFees),
      host: listing.host.firstName
    });

    viewButton.dataset.listingId = listing.id;
    viewButton.textContent = t("results.viewDeal");

    elements.listingGrid.appendChild(node);
  }
}

function renderLoadingState() {
  elements.listingGrid.innerHTML = "";

  for (let index = 0; index < 6; index += 1) {
    const skeleton = document.createElement("article");
    skeleton.className = "listing-card";
    skeleton.innerHTML = `
      <div style="background: linear-gradient(90deg, #edf2fb, #f7f9fe, #edf2fb); animation: pulse 1.4s infinite;"></div>
      <div style="padding: 0.95rem;">
        <div style="height: 14px; width: 30%; background: #ecf1f8; border-radius: 6px;"></div>
        <div style="margin-top: 0.7rem; height: 19px; width: 82%; background: #ecf1f8; border-radius: 6px;"></div>
        <div style="margin-top: 0.6rem; height: 13px; width: 96%; background: #ecf1f8; border-radius: 6px;"></div>
      </div>
    `;
    elements.listingGrid.appendChild(skeleton);
  }

  elements.resultsMeta.textContent = t("results.loading");
}

function updateResultsMeta() {
  if (state.totalCount === 0) {
    elements.resultsMeta.textContent = t("meta.noResults");
    return;
  }

  const start = (state.page - 1) * state.pageSize + 1;
  const end = Math.min(state.page * state.pageSize, state.totalCount);

  elements.resultsMeta.textContent = t("meta.showingRange", {
    start,
    end,
    total: state.totalCount
  });
}

function updatePagination() {
  elements.pagination.hidden = state.totalPages <= 1;
  elements.pageLabel.textContent = t("meta.pageOf", {
    page: state.page,
    total: state.totalPages
  });
  elements.prevPageBtn.disabled = state.page <= 1;
  elements.nextPageBtn.disabled = state.page >= state.totalPages;
}

function validateSearchForm() {
  if (elements.checkInInput.value && elements.checkOutInput.value && elements.checkOutInput.value <= elements.checkInInput.value) {
    return t("msg.invalidDateRange");
  }

  const minPrice = Number.parseInt(elements.minPriceInput.value, 10);
  const maxPrice = Number.parseInt(elements.maxPriceInput.value, 10);

  if (!Number.isNaN(minPrice) && !Number.isNaN(maxPrice) && minPrice > maxPrice) {
    return t("msg.invalidPriceRange");
  }

  return "";
}

function clearHomeMessages() {
  elements.formMessage.textContent = "";
  elements.statusBanner.hidden = true;
  elements.statusBanner.textContent = "";
}

function showHomeFormMessage(message) {
  elements.formMessage.textContent = message;
}

function showHomeStatus(message, isError) {
  configureStatusBanner(elements.statusBanner, message, isError);
}

async function loadListingDetails(listingId) {
  state.pendingBooking = null;
  elements.bookingSuccessCard.hidden = true;
  elements.bookingSummary.textContent = "";
  elements.paymentMessage.textContent = "";
  elements.bookingFormMessage.textContent = "";

  elements.detailsContent.hidden = true;
  configureStatusBanner(elements.detailsStatusBanner, t("msg.loadingDetails"), false);

  try {
    const { response, data } = await requestJson(`/api/listings/${listingId}`, { auth: true });

    if (!response.ok) {
      if (response.status === 404) {
        throw new Error(t("msg.detailsNotFound"));
      }

      throw new Error(extractError(data, `Failed to load listing (${response.status})`));
    }

    state.currentListing = data.listing;
    renderListingDetails(data.listing);
    elements.detailsContent.hidden = false;
    elements.detailsStatusBanner.hidden = true;
  } catch (error) {
    state.currentListing = null;
    configureStatusBanner(
      elements.detailsStatusBanner,
      error instanceof Error ? error.message : t("msg.detailsNotFound"),
      true
    );
  }
}

function renderListingDetails(listing) {
  elements.detailsLocation.textContent = `${listing.city}, ${listing.country}`;
  elements.detailsTitle.textContent = listing.title;
  elements.detailsRatingValue.textContent = Number(listing.averageRating || 0).toFixed(1);
  elements.detailsReviewCount.textContent = t("details.reviews", { count: listing.reviewCount || 0 });
  elements.detailsDescription.textContent = listing.description;

  renderPills(elements.detailsQuickMeta, [
    `${listing.propertyType}`,
    t("meta.guests", { count: listing.maxGuests }),
    t("meta.bedrooms", { count: listing.bedrooms }),
    t("meta.beds", { count: listing.beds }),
    `${listing.bathrooms} ${t("admin.bathrooms")}`,
    listing.instantBook ? t("search.instantBook") : t("status.draft")
  ]);

  const amenityNames = (listing.amenities || []).map((amenity) => amenity.name);
  renderPills(elements.detailsAmenities, amenityNames.length > 0 ? amenityNames : [t("msg.noAmenities")]);

  elements.detailsHostName.textContent = `${listing.host.firstName} ${listing.host.lastName}`;
  elements.detailsHostBio.textContent = listing.host.bio?.trim() || "";

  elements.detailsPriceLine.textContent = `${formatUsd(listing.pricePerNight)} ${t("meta.night")}`;
  elements.detailsFeesLine.textContent = t("meta.feesHost", {
    fees: formatUsd(Number(listing.cleaningFee || 0) + Number(listing.serviceFee || 0)),
    host: listing.host.firstName
  });

  renderGallery(listing.photos || []);
  prepareBookingFormDefaults(listing);
}

function renderGallery(photos) {
  elements.detailsGallery.innerHTML = "";

  const usablePhotos = photos.length > 0 ? photos : [{ url: placeholderImageUrl() }];

  for (const photo of usablePhotos.slice(0, 6)) {
    const image = document.createElement("img");
    image.className = "gallery-image";
    image.src = photo.url || placeholderImageUrl();
    image.alt = "Listing photo";
    image.loading = "lazy";
    elements.detailsGallery.appendChild(image);
  }
}

function prepareBookingFormDefaults(listing) {
  const tomorrow = addDays(new Date(), 1);
  const threeDaysLater = addDays(new Date(), 4);

  const checkInValue = toDateInputValue(tomorrow);
  const checkOutValue = toDateInputValue(threeDaysLater);

  elements.detailsCheckInInput.value = checkInValue;
  elements.detailsCheckInInput.min = checkInValue;

  elements.detailsCheckOutInput.value = checkOutValue;
  elements.detailsCheckOutInput.min = checkOutValue;

  elements.detailsGuestsInput.max = String(Math.max(1, Number(listing.maxGuests || 1)));
  elements.detailsGuestsInput.value = String(Math.min(2, Number(listing.maxGuests || 1)));
  elements.specialRequestsInput.value = "";
}

async function handleBookingSubmit(event) {
  event.preventDefault();
  elements.bookingFormMessage.textContent = "";
  elements.paymentMessage.textContent = "";

  if (!state.currentListing) {
    elements.bookingFormMessage.textContent = t("msg.bookingCannotBeforeLoad");
    return;
  }

  if (!state.auth?.token) {
    openAuthModal("login", t("msg.signInRequiredBooking"));
    return;
  }

  if (elements.detailsCheckOutInput.value <= elements.detailsCheckInInput.value) {
    elements.bookingFormMessage.textContent = t("msg.invalidDateRange");
    return;
  }

  const guestsCount = Number.parseInt(elements.detailsGuestsInput.value, 10);
  if (Number.isNaN(guestsCount) || guestsCount < 1) {
    elements.bookingFormMessage.textContent = t("msg.validGuestCount");
    return;
  }

  const bookButton = document.getElementById("bookNowBtn");
  bookButton.disabled = true;

  try {
    const { response, data } = await requestJson("/api/bookings", {
      method: "POST",
      auth: true,
      body: {
        listingId: state.currentListing.id,
        checkInDate: elements.detailsCheckInInput.value,
        checkOutDate: elements.detailsCheckOutInput.value,
        guestsCount,
        specialRequests: elements.specialRequestsInput.value.trim() || null
      }
    });

    if (!response.ok) {
      throw new Error(extractError(data, t("msg.bookingFailedCode", { status: response.status })));
    }

    state.pendingBooking = data;

    elements.bookingSuccessCard.hidden = false;
    elements.bookingSummary.textContent = t("msg.bookingCreated", {
      id: shortId(data.id),
      status: data.status,
      total: formatUsd(data.totalPrice)
    });

    elements.bookingFormMessage.style.color = "#027a48";
    elements.bookingFormMessage.textContent = t("msg.bookingCreatedHint");
  } catch (error) {
    elements.bookingFormMessage.style.color = "#b42318";
    elements.bookingFormMessage.textContent = error instanceof Error ? error.message : t("msg.bookingFailed");
  } finally {
    bookButton.disabled = false;
  }
}

async function handlePayNow() {
  elements.paymentMessage.textContent = "";

  if (!state.pendingBooking) {
    elements.paymentMessage.textContent = t("msg.payCreateBookingFirst");
    return;
  }

  if (!state.auth?.token) {
    openAuthModal("login", t("msg.loginRequiredPayment"));
    return;
  }

  elements.payNowBtn.disabled = true;

  try {
    const payment = await ensurePayment(state.pendingBooking.id);

    if (payment.status === "Paid") {
      elements.paymentMessage.style.color = "#027a48";
      elements.paymentMessage.textContent = t("msg.paymentAlready", { id: shortId(payment.id) });
      return;
    }

    const { response, data } = await requestJson(`/api/payments/${payment.id}/status`, {
      method: "PATCH",
      auth: true,
      body: { status: "Paid" }
    });

    if (!response.ok) {
      throw new Error(extractError(data, t("msg.paymentFailedCode", { status: response.status })));
    }

    elements.paymentMessage.style.color = "#027a48";
    elements.paymentMessage.textContent = t("msg.paymentSuccess", {
      reference: data.transactionReference || shortId(data.id)
    });
  } catch (error) {
    elements.paymentMessage.style.color = "#b42318";
    elements.paymentMessage.textContent = error instanceof Error ? error.message : t("msg.paymentFailed");
  } finally {
    elements.payNowBtn.disabled = false;
  }
}

async function ensurePayment(bookingId) {
  const { response, data } = await requestJson("/api/payments", {
    method: "POST",
    auth: true,
    body: { bookingId }
  });

  if (response.status === 201 || response.status === 409) {
    return data;
  }

  throw new Error(extractError(data, `Unable to initialize payment (${response.status})`));
}

async function loadAdminData(force = false) {
  if (!isCurrentUserAdmin()) {
    return;
  }

  if (!force && state.adminDashboard && state.adminUsers.length > 0 && state.adminListings.length > 0) {
    renderAdmin();
    return;
  }

  configureStatusBanner(elements.adminStatusBanner, t("results.loading"), false);

  try {
    const [dashboardResult, usersResult, listingsResult, amenitiesResult] = await Promise.all([
      requestJson("/api/admin/dashboard", { auth: true }),
      requestJson("/api/admin/users?page=1&pageSize=200", { auth: true }),
      requestJson("/api/admin/listings?page=1&pageSize=200", { auth: true }),
      requestJson("/api/listings/amenities")
    ]);

    if (!dashboardResult.response.ok || !usersResult.response.ok || !listingsResult.response.ok || !amenitiesResult.response.ok) {
      throw new Error(t("msg.adminDataLoadFail"));
    }

    state.adminDashboard = dashboardResult.data;
    state.adminUsers = usersResult.data.items || [];
    state.adminListings = listingsResult.data.items || [];
    state.amenities = amenitiesResult.data || [];

    elements.adminStatusBanner.hidden = true;
    renderAdmin();
  } catch (error) {
    configureStatusBanner(
      elements.adminStatusBanner,
      error instanceof Error ? error.message : t("msg.adminDataLoadFail"),
      true
    );
  }
}

function renderAdmin() {
  renderAdminDashboard();
  renderAdminUsersTable();
  renderAdminListingsTable();
  renderAmenitiesHint();

  if (state.auth?.user?.firstName) {
    elements.adminSubtitle.textContent = `${t("admin.subtitle")} ${state.auth.user.firstName}.`;
  }
}

function renderAdminDashboard() {
  const dashboard = state.adminDashboard;
  if (!dashboard) {
    elements.adminDashboardGrid.innerHTML = "";
    return;
  }

  const cards = [
    { label: t("admin.dashboard.users"), value: dashboard.usersCount ?? 0 },
    { label: t("admin.dashboard.hosts"), value: dashboard.activeHosts ?? 0 },
    { label: t("admin.dashboard.listings"), value: dashboard.listingsCount ?? 0 },
    { label: t("admin.dashboard.revenue"), value: formatUsd(dashboard.revenuePaid ?? 0) }
  ];

  elements.adminDashboardGrid.innerHTML = cards
    .map((card) => `
      <article class="admin-kpi-card">
        <p class="admin-kpi-title">${escapeHtml(card.label)}</p>
        <p class="admin-kpi-value">${escapeHtml(String(card.value))}</p>
      </article>
    `)
    .join("");
}

function renderAdminUsersTable() {
  const query = elements.adminUserSearchInput.value.trim().toLowerCase();

  const rows = state.adminUsers.filter((user) => {
    if (!query) {
      return true;
    }

    const haystack = `${user.firstName} ${user.lastName} ${user.email} ${user.role}`.toLowerCase();
    return haystack.includes(query);
  });

  if (rows.length === 0) {
    elements.adminUsersBody.innerHTML = `<tr><td colspan="5">${escapeHtml(t("msg.adminNoUsers"))}</td></tr>`;
    return;
  }

  elements.adminUsersBody.innerHTML = rows
    .map((user) => {
      const roleText = translateRole(user.role);
      const activeText = user.isActive ? t("common.yes") : t("common.no");
      const toggleText = user.isActive ? t("admin.action.deactivate") : t("admin.action.activate");
      const canDeleteHost = user.role === "Host";
      const isCurrentUser = state.auth?.user?.id === user.id;

      return `
        <tr>
          <td>${escapeHtml(`${user.firstName} ${user.lastName}`)}</td>
          <td>${escapeHtml(user.email)}</td>
          <td>${escapeHtml(roleText)}</td>
          <td>${escapeHtml(activeText)}</td>
          <td>
            <div class="admin-actions">
              <button class="action-btn" data-action="toggle-active" data-user-id="${user.id}" data-next-active="${(!user.isActive).toString()}">${escapeHtml(toggleText)}</button>
              ${canDeleteHost && !isCurrentUser
                ? `<button class="action-btn warn" data-action="delete-host" data-user-id="${user.id}" data-user-name="${escapeHtmlAttr(`${user.firstName} ${user.lastName}`)}">${escapeHtml(t("admin.action.deleteHost"))}</button>`
                : ""
              }
            </div>
          </td>
        </tr>
      `;
    })
    .join("");
}

function renderAdminListingsTable() {
  if (state.adminListings.length === 0) {
    elements.adminListingsBody.innerHTML = `<tr><td colspan="6">${escapeHtml(t("msg.adminNoListings"))}</td></tr>`;
    return;
  }

  elements.adminListingsBody.innerHTML = state.adminListings
    .map((listing) => `
      <tr>
        <td>${escapeHtml(listing.title)}</td>
        <td>${escapeHtml(`${listing.city}, ${listing.country}`)}</td>
        <td>${escapeHtml(`${listing.host.firstName} ${listing.host.lastName}`)}</td>
        <td>${escapeHtml(translateStatus(listing.status))}</td>
        <td>${escapeHtml(formatUsd(listing.pricePerNight))}</td>
        <td>
          <div class="admin-actions">
            <button class="action-btn primary" data-action="edit-listing" data-listing-id="${listing.id}">${escapeHtml(t("admin.action.edit"))}</button>
          </div>
        </td>
      </tr>
    `)
    .join("");
}

function renderAmenitiesHint() {
  if (state.amenities.length === 0) {
    elements.amenitiesHint.textContent = "";
    return;
  }

  const summary = state.amenities
    .slice(0, 12)
    .map((amenity) => `${amenity.id}:${amenity.name}`)
    .join("  |  ");

  elements.amenitiesHint.textContent = summary;
}

async function handleAdminUsersActions(event) {
  const target = event.target;
  if (!(target instanceof HTMLElement)) {
    return;
  }

  const actionButton = target.closest("button[data-action]");
  if (!(actionButton instanceof HTMLButtonElement)) {
    return;
  }

  const action = actionButton.dataset.action;
  const userId = actionButton.dataset.userId;

  if (!action || !userId) {
    return;
  }

  if (!isCurrentUserAdmin()) {
    configureStatusBanner(elements.adminStatusBanner, t("admin.forbidden"), true);
    return;
  }

  actionButton.disabled = true;

  try {
    if (action === "toggle-active") {
      const nextActive = actionButton.dataset.nextActive === "true";
      const { response, data } = await requestJson(`/api/admin/users/${userId}/active/${nextActive.toString()}`, {
        method: "PATCH",
        auth: true
      });

      if (!response.ok) {
        throw new Error(extractError(data, t("msg.couldNotUpdateUserStatus")));
      }

      await loadAdminData(true);
      return;
    }

    if (action === "delete-host") {
      const name = actionButton.dataset.userName || t("role.host").toLowerCase();
      const confirmed = window.confirm(t("admin.confirmDeleteHost", { name }));
      if (!confirmed) {
        return;
      }

      const { response, data } = await requestJson(`/api/admin/users/${userId}`, {
        method: "DELETE",
        auth: true
      });

      if (!response.ok) {
        throw new Error(extractError(data, t("msg.couldNotDeleteHost")));
      }

      await loadAdminData(true);
    }
  } catch (error) {
    configureStatusBanner(elements.adminStatusBanner, error instanceof Error ? error.message : t("msg.actionFailed"), true);
  } finally {
    actionButton.disabled = false;
  }
}

async function handleAdminListingsActions(event) {
  const target = event.target;
  if (!(target instanceof HTMLElement)) {
    return;
  }

  const actionButton = target.closest("button[data-action]");
  if (!(actionButton instanceof HTMLButtonElement)) {
    return;
  }

  const action = actionButton.dataset.action;

  if (action === "edit-listing") {
    const listingId = actionButton.dataset.listingId;
    if (!listingId) {
      return;
    }

    await openListingEditModal(listingId);
  }
}

async function openListingEditModal(listingId) {
  if (!isCurrentUserAdmin()) {
    configureStatusBanner(elements.adminStatusBanner, t("admin.forbidden"), true);
    return;
  }

  elements.listingEditMessage.textContent = t("results.loading");
  elements.listingEditModal.hidden = false;
  document.body.style.overflow = "hidden";

  try {
    const { response, data } = await requestJson(`/api/listings/${listingId}`, { auth: true });

    if (!response.ok) {
      throw new Error(extractError(data, t("msg.couldNotLoadListing")));
    }

    const listing = data.listing;
    state.editingListingStatus = listing.status;

    elements.editListingIdInput.value = listing.id;
    elements.editTitleInput.value = listing.title;
    elements.editDescriptionInput.value = listing.description;
    elements.editPropertyTypeInput.value = listing.propertyType;
    elements.editStatusSelect.value = listing.status;
    elements.editCountryInput.value = listing.country;
    elements.editCityInput.value = listing.city;
    elements.editAddressInput.value = listing.addressLine;
    elements.editLatitudeInput.value = listing.latitude;
    elements.editLongitudeInput.value = listing.longitude;
    elements.editMaxGuestsInput.value = listing.maxGuests;
    elements.editBedroomsInput.value = listing.bedrooms;
    elements.editBedsInput.value = listing.beds;
    elements.editBathroomsInput.value = listing.bathrooms;
    elements.editPriceInput.value = listing.pricePerNight;
    elements.editCleaningFeeInput.value = listing.cleaningFee;
    elements.editServiceFeeInput.value = listing.serviceFee;
    elements.editInstantBookInput.checked = Boolean(listing.instantBook);

    const amenityIds = (listing.amenities || []).map((amenity) => amenity.id).join(",");
    elements.editAmenityIdsInput.value = amenityIds;

    const photoUrls = (listing.photos || []).map((photo) => photo.url).join("\n");
    elements.editPhotoUrlsInput.value = photoUrls;

    const availabilityLines = (data.availabilityBlocks || [])
      .map((block) => `${block.startDate},${block.endDate},${block.reason || ""}`)
      .join("\n");
    elements.editAvailabilityInput.value = availabilityLines;

    elements.listingEditMessage.textContent = "";
  } catch (error) {
    elements.listingEditMessage.textContent = error instanceof Error ? error.message : t("msg.couldNotLoadListing");
  }
}

function closeListingEditModal() {
  elements.listingEditModal.hidden = true;
  elements.listingEditMessage.textContent = "";
  document.body.style.overflow = "";
}

async function handleSaveListingEdit(event) {
  event.preventDefault();

  const listingId = elements.editListingIdInput.value;
  if (!listingId) {
    elements.listingEditMessage.textContent = t("msg.listingIdMissing");
    return;
  }

  const amenityIds = parseAmenityIds(elements.editAmenityIdsInput.value);
  const photoInputs = parsePhotoUrls(elements.editPhotoUrlsInput.value);
  const availabilityBlocks = parseAvailabilityBlocks(elements.editAvailabilityInput.value);

  if (photoInputs.length === 0) {
    elements.listingEditMessage.textContent = t("msg.atLeastOnePhotoRequired");
    return;
  }

  const payload = {
    title: elements.editTitleInput.value.trim(),
    description: elements.editDescriptionInput.value.trim(),
    propertyType: elements.editPropertyTypeInput.value.trim(),
    country: elements.editCountryInput.value.trim(),
    city: elements.editCityInput.value.trim(),
    addressLine: elements.editAddressInput.value.trim(),
    latitude: Number.parseFloat(elements.editLatitudeInput.value),
    longitude: Number.parseFloat(elements.editLongitudeInput.value),
    maxGuests: Number.parseInt(elements.editMaxGuestsInput.value, 10),
    bedrooms: Number.parseInt(elements.editBedroomsInput.value, 10),
    beds: Number.parseInt(elements.editBedsInput.value, 10),
    bathrooms: Number.parseFloat(elements.editBathroomsInput.value),
    pricePerNight: Number.parseFloat(elements.editPriceInput.value),
    cleaningFee: Number.parseFloat(elements.editCleaningFeeInput.value),
    serviceFee: Number.parseFloat(elements.editServiceFeeInput.value),
    instantBook: elements.editInstantBookInput.checked,
    amenityIds,
    photos: photoInputs,
    availabilityBlocks
  };

  if (!payload.title || !payload.description || !payload.propertyType || !payload.country || !payload.city || !payload.addressLine) {
    elements.listingEditMessage.textContent = t("msg.fillRequiredFields");
    return;
  }

  if (Number.isNaN(payload.latitude) || Number.isNaN(payload.longitude)) {
    elements.listingEditMessage.textContent = t("msg.invalidCoordinates");
    return;
  }

  elements.listingEditMessage.style.color = "#475467";
  elements.listingEditMessage.textContent = t("results.loading");

  const selectedStatus = elements.editStatusSelect.value;

  try {
    const { response, data } = await requestJson(`/api/listings/${listingId}`, {
      method: "PUT",
      auth: true,
      body: payload
    });

    if (!response.ok) {
      throw new Error(extractError(data, `${t("msg.updateFailed")} (${response.status})`));
    }

    if (selectedStatus && selectedStatus !== state.editingListingStatus) {
      const statusResult = await requestJson(`/api/admin/listings/${listingId}/status/${encodeURIComponent(selectedStatus)}`, {
        method: "PATCH",
        auth: true
      });

      if (!statusResult.response.ok) {
        throw new Error(extractError(statusResult.data, t("msg.statusUpdateFailed")));
      }
    }

    elements.listingEditMessage.style.color = "#027a48";
    elements.listingEditMessage.textContent = t("admin.saved");

    await loadAdminData(true);

    if (state.currentListing?.id === listingId && !elements.detailsView.hidden) {
      await loadListingDetails(listingId);
    }

    setTimeout(() => {
      closeListingEditModal();
    }, 450);
  } catch (error) {
    elements.listingEditMessage.style.color = "#b42318";
    elements.listingEditMessage.textContent = error instanceof Error ? error.message : t("msg.updateFailed");
  }
}

function parseAmenityIds(value) {
  return value
    .split(/[\s,]+/)
    .map((token) => Number.parseInt(token.trim(), 10))
    .filter((number) => Number.isInteger(number) && number > 0)
    .filter((number, index, source) => source.indexOf(number) === index);
}

function parsePhotoUrls(value) {
  return value
    .split(/\r?\n/)
    .map((line) => line.trim())
    .filter((line) => line.length > 0)
    .map((url, index) => ({
      url,
      isPrimary: index === 0,
      displayOrder: index
    }));
}

function parseAvailabilityBlocks(value) {
  const lines = value
    .split(/\r?\n/)
    .map((line) => line.trim())
    .filter((line) => line.length > 0);

  const blocks = [];

  for (const line of lines) {
    const parts = line.split(",");
    if (parts.length < 2) {
      continue;
    }

    const startDate = parts[0].trim();
    const endDate = parts[1].trim();
    const reason = parts.slice(2).join(",").trim();

    if (!isIsoDate(startDate) || !isIsoDate(endDate)) {
      continue;
    }

    blocks.push({
      startDate,
      endDate,
      reason: reason || null
    });
  }

  return blocks;
}

function isIsoDate(value) {
  return /^\d{4}-\d{2}-\d{2}$/.test(value);
}

function updateAuthUI() {
  const authenticated = Boolean(state.auth?.token && state.auth?.user);

  elements.openAuthBtn.hidden = authenticated;
  elements.userMenu.hidden = !authenticated;

  if (!authenticated) {
    elements.userBadge.textContent = "";
    elements.navAdminLink.hidden = true;
    if (window.location.pathname === "/admin") {
      showAdminView();
    }
    return;
  }

  const roleText = translateRole(state.auth.user.role);
  elements.userBadge.textContent = `${state.auth.user.firstName} (${roleText})`;

  const isAdmin = isCurrentUserAdmin();
  elements.navAdminLink.hidden = !isAdmin;

  if (window.location.pathname === "/admin" && !isAdmin) {
    navigateTo("/");
    showHomeStatus(t("admin.forbidden"), true);
  }
}

function openAuthModal(tab, message = "") {
  setAuthTab(tab);
  elements.authMessage.textContent = message;
  elements.authModal.hidden = false;
  document.body.style.overflow = "hidden";
}

function closeAuthModal() {
  elements.authModal.hidden = true;
  elements.authMessage.textContent = "";
  document.body.style.overflow = "";
}

function setAuthTab(tab) {
  const showLogin = tab === "login";

  elements.loginTabBtn.classList.toggle("active", showLogin);
  elements.registerTabBtn.classList.toggle("active", !showLogin);

  elements.loginForm.hidden = !showLogin;
  elements.registerForm.hidden = showLogin;
}

async function handleLoginSubmit(event) {
  event.preventDefault();
  elements.authMessage.textContent = "";

  const email = elements.loginEmailInput.value.trim();
  const password = elements.loginPasswordInput.value;

  if (!email || !password) {
    elements.authMessage.textContent = t("msg.enterEmailPassword");
    return;
  }

  try {
    const { response, data } = await requestJson("/api/auth/login", {
      method: "POST",
      body: { email, password }
    });

    if (!response.ok) {
      throw new Error(extractError(data, "Invalid login credentials."));
    }

    setAuthState(data);
    updateAuthUI();
    closeAuthModal();

    if (!elements.homeView.hidden) {
      showHomeStatus(t("msg.welcomeBack", { name: data.user.firstName }), false);
    } else {
      elements.bookingFormMessage.style.color = "#027a48";
      elements.bookingFormMessage.textContent = t("msg.welcomeBack", { name: data.user.firstName });
    }

    if (window.location.pathname === "/admin") {
      showAdminView();
    }
  } catch (error) {
    elements.authMessage.textContent = error instanceof Error ? error.message : t("msg.signInFailed");
  }
}

async function handleRegisterSubmit(event) {
  event.preventDefault();
  elements.authMessage.textContent = "";

  const firstName = elements.registerFirstNameInput.value.trim();
  const lastName = elements.registerLastNameInput.value.trim();
  const email = elements.registerEmailInput.value.trim();
  const password = elements.registerPasswordInput.value;
  const role = elements.registerRoleInput.value;

  if (!firstName || !lastName || !email || !password) {
    elements.authMessage.textContent = t("msg.completeRequiredFields");
    return;
  }

  try {
    const { response, data } = await requestJson("/api/auth/register", {
      method: "POST",
      body: { firstName, lastName, email, password, role }
    });

    if (!response.ok) {
      throw new Error(extractError(data, t("msg.registrationFailed")));
    }

    setAuthState(data);
    updateAuthUI();
    closeAuthModal();

    if (!elements.homeView.hidden) {
      showHomeStatus(t("msg.accountCreated", { name: data.user.firstName }), false);
    } else {
      elements.bookingFormMessage.style.color = "#027a48";
      elements.bookingFormMessage.textContent = t("msg.accountCreated", { name: data.user.firstName });
    }

    if (window.location.pathname === "/admin") {
      showAdminView();
    }
  } catch (error) {
    elements.authMessage.textContent = error instanceof Error ? error.message : t("msg.registrationFailed");
  }
}

function handleLogout() {
  clearAuthState();
  updateAuthUI();

  state.pendingBooking = null;
  elements.bookingSuccessCard.hidden = true;
  elements.paymentMessage.textContent = "";

  if (!elements.homeView.hidden) {
    showHomeStatus(t("msg.signedOut"), false);
    return;
  }

  elements.bookingFormMessage.textContent = t("msg.signedOut");
  elements.bookingFormMessage.style.color = "#b42318";

  if (window.location.pathname === "/admin") {
    navigateTo("/");
  }
}

function isCurrentUserAdmin() {
  return state.auth?.user?.role === "Admin";
}

function loadAuthState() {
  const serialized = window.localStorage.getItem(AUTH_STORAGE_KEY);
  if (!serialized) {
    return null;
  }

  try {
    const parsed = JSON.parse(serialized);

    if (!parsed?.token || !parsed?.user || !parsed?.expiresAtUtc) {
      return null;
    }

    const expiryTimestamp = Date.parse(parsed.expiresAtUtc);
    if (Number.isFinite(expiryTimestamp) && expiryTimestamp < Date.now()) {
      window.localStorage.removeItem(AUTH_STORAGE_KEY);
      return null;
    }

    return parsed;
  } catch {
    return null;
  }
}

function setAuthState(authPayload) {
  state.auth = {
    token: authPayload.token,
    user: authPayload.user,
    expiresAtUtc: authPayload.expiresAtUtc
  };

  window.localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(state.auth));
}

function clearAuthState() {
  state.auth = null;
  window.localStorage.removeItem(AUTH_STORAGE_KEY);
}

function loadLanguageState() {
  const saved = window.localStorage.getItem(LANGUAGE_STORAGE_KEY);
  if (saved && translations[saved]) {
    return saved;
  }

  return "en";
}

function setLanguage(language) {
  if (!translations[language]) {
    return;
  }

  state.language = language;
  window.localStorage.setItem(LANGUAGE_STORAGE_KEY, language);
  elements.languageSelect.value = language;

  applyTranslations();

  if (!elements.homeView.hidden) {
    renderListingCards(state.homeListings);
    updateResultsMeta();
    updatePagination();
  }

  if (!elements.detailsView.hidden && state.currentListing) {
    renderListingDetails(state.currentListing);
  }

  if (!elements.adminView.hidden) {
    renderAdmin();
  }

  updateAuthUI();
}

function applyTranslations() {
  document.documentElement.lang = state.language;
  document.title = t("meta.title");

  document.querySelectorAll("[data-i18n]").forEach((element) => {
    const key = element.dataset.i18n;
    if (!key) {
      return;
    }

    element.textContent = t(key);
  });

  document.querySelectorAll("[data-i18n-placeholder]").forEach((element) => {
    const key = element.dataset.i18nPlaceholder;
    if (!key || !(element instanceof HTMLInputElement || element instanceof HTMLTextAreaElement)) {
      return;
    }

    element.placeholder = t(key);
  });
}

async function requestJson(url, options = {}) {
  const headers = new Headers(options.headers || {});

  if (options.body !== undefined) {
    headers.set("Content-Type", "application/json");
  }

  if (options.auth && state.auth?.token) {
    headers.set("Authorization", `Bearer ${state.auth.token}`);
  }

  const response = await fetch(url, {
    method: options.method || "GET",
    headers,
    body: options.body !== undefined ? JSON.stringify(options.body) : undefined
  });

  const contentType = response.headers.get("content-type") || "";
  let data = null;

  if (contentType.includes("application/json")) {
    data = await response.json();
  } else {
    data = await response.text();
  }

  if (response.status === 401 && options.auth) {
    clearAuthState();
    updateAuthUI();
  }

  return { response, data };
}

function configureStatusBanner(element, message, isError) {
  element.hidden = false;
  element.textContent = message;
  element.style.borderColor = isError ? "#fecdca" : "#b2ddff";
  element.style.background = isError ? "#fef3f2" : "#eff8ff";
  element.style.color = isError ? "#b42318" : "#175cd3";
}

function extractError(data, fallbackMessage) {
  if (data && typeof data === "object") {
    if (typeof data.error === "string") {
      return data.error;
    }

    if (typeof data.detail === "string") {
      return data.detail;
    }

    if (typeof data.title === "string") {
      return data.title;
    }
  }

  return fallbackMessage;
}

function translateRole(role) {
  if (!role) {
    return "";
  }

  return t(`role.${String(role).toLowerCase()}`) || role;
}

function translateStatus(status) {
  if (!status) {
    return "";
  }

  return t(`status.${String(status).toLowerCase()}`) || status;
}

function renderPills(container, values) {
  container.innerHTML = "";

  for (const value of values) {
    const pill = document.createElement("span");
    pill.className = "meta-pill";
    pill.textContent = value;
    container.appendChild(pill);
  }
}

function alignCheckoutDate(checkInElement, checkOutElement) {
  if (!checkInElement.value) {
    return;
  }

  const minCheckoutDate = addDays(new Date(checkInElement.value), 1);
  const minCheckoutText = toDateInputValue(minCheckoutDate);

  checkOutElement.min = minCheckoutText;

  if (checkOutElement.value && checkOutElement.value <= checkInElement.value) {
    checkOutElement.value = minCheckoutText;
  }
}

function formatUsd(value) {
  return new Intl.NumberFormat("en-US", {
    style: "currency",
    currency: "USD",
    maximumFractionDigits: 0
  }).format(Number(value || 0));
}

function clampText(text, maxLength) {
  if (!text) {
    return "";
  }

  if (text.length <= maxLength) {
    return text;
  }

  return `${text.slice(0, maxLength - 1)}...`;
}

function shortId(value) {
  if (!value) {
    return "";
  }

  return String(value).split("-")[0];
}

function placeholderImageUrl() {
  return "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?auto=format&fit=crop&w=1200&q=80";
}

function addDays(date, days) {
  const next = new Date(date);
  next.setDate(next.getDate() + days);
  return next;
}

function toDateInputValue(date) {
  return date.toISOString().split("T")[0];
}

function escapeHtml(value) {
  return String(value)
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll('"', "&quot;")
    .replaceAll("'", "&#39;");
}

function escapeHtmlAttr(value) {
  return escapeHtml(value).replaceAll("`", "&#96;");
}

function t(key, variables = {}) {
  const language = translations[state.language] ? state.language : "en";
  const baseText = translations[language]?.[key] ?? translations.en[key] ?? key;

  return String(baseText).replace(/\{(\w+)\}/g, (_match, variableName) => {
    const replacement = variables[variableName];
    return replacement === undefined || replacement === null ? `{${variableName}}` : String(replacement);
  });
}
