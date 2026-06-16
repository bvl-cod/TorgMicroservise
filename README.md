# Торг Microservise



Имеется пара микросервисов, реализующих модули электронной коммерции на основе микросервисов «Каталог», «Корзина», «Скидки» и «Заказ», с использованием NoSQL (Redis) и реляционных баз данных (PostgreSQL, SQL Server), взаимодействие осуществляется через RabbitMQ Event Driven Communication и с помощью Yarp API Gateway. Скидка расчитывается при помощи grpc сервиса.
Мониторинг ведется через: kibana, elasticsearch, portainer, webstatus.

![microservices](https://github.com/aspnetrun/run-aspnetcore-microservices/assets/1147445/efe5e688-67f2-4ddd-af37-d9d3658aede4)


## Адреса сервисов
* http://localhost:6005/ 
- Страница доступа к каталогу.
* http://localhost:6006/hc-ui 
- Страница доступа к проверке состояний служб.
* http://localhost:9000/ 
- Portainer
* http://localhost:5601/
- Elastic kibana