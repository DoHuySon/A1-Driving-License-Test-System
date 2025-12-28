CREATE DATABASE [ExamA1DB];

--DROP DATABASE [ExamA1DB];

-- DROP TABLE Account;
CREATE TABLE Account (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL,
    Password NVARCHAR(50) NOT NULL,
    Phone NVARCHAR(100) NOT NULL,
	Role int,
	CreateAt DATE
);
--Delete from Account where Id = 4;

-- DROP TABLE QuizSet;
CREATE TABLE QuizSet (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL
);
-- DROP TABLE Question;
CREATE TABLE Question (
    Id INT PRIMARY KEY IDENTITY(1,1),
    QuizSetId INT NOT NULL,
    Text NVARCHAR(1000) NOT NULL,
	AnswerCorrect NVARCHAR(1000) NOT NULL,
    FOREIGN KEY (QuizSetId) REFERENCES QuizSet(Id)
);
-- DROP TABLE Answer;
CREATE TABLE Answer (
	Id INT PRIMARY KEY IDENTITY(1,1),
    QuestionId INT NOT NULL, 
    Text NVARCHAR(1000) NOT NULL,
    FOREIGN KEY (QuestionId) REFERENCES Question(Id)
);
-- DROP TABLE Score;
CREATE TABLE Score (
    Id INT PRIMARY KEY IDENTITY(1,1),
    QuizSetId INT NOT NULL,
    UserId INT NOT NULL,
    Score INT NOT NULL,
    DateCompleted DATETIME NOT NULL,
    FOREIGN KEY (QuizSetId) REFERENCES QuizSet(Id),
    FOREIGN KEY (UserId) REFERENCES Account(Id)
);
INSERT INTO Account (Username,Password,Phone,Role,CreateAt) VALUES ('son',1,098888888888,1,GETDATE());
INSERT INTO Account (Username,Password,Phone,Role,CreateAt) VALUES ('do',1,098888888888,2,GETDATE());

INSERT INTO QuizSet (Name) VALUES (N'Đề 1');
INSERT INTO QuizSet (Name) VALUES (N'Đề 2');
INSERT INTO QuizSet (Name) VALUES (N'Đề 3');
INSERT INTO QuizSet (Name) VALUES (N'Đề 4');
INSERT INTO QuizSet (Name) VALUES (N'Đề 5');

INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (1,N'Phần của đường bộ được sử dụng cho các phương tiện giao thông qua lại là gì?', N'Phần đường xe chạy.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (1,N'Phương tiện tham gia giao thông đường bộ” gồm những loại nào?', N'4-Cả ý 1 và ý 2.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (1,N'Sử dụng rượu bia khi lái xe, nếu bị phát hiện thì bị xử lý như thế nào?', N'Bị xử phạt hành chính hoặc có thể bị xử lý hình sự tùy theo mức độ vi phạm.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (1,N'Bạn đang lái xe phía trước có một xe cứu thương đang phát tín hiệu ưu tiên bạn có được phép vượt hay không?', N'Không được vượt.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (1,N'Hành vi sử dụng xe mô tô để kéo, đẩy xe mô tô khác bị hết xăng đến trạm mua xăng có được phép hay không?', N'Không được phép.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (2,N'Biển báo hiệu hình tròn có nền xanh lam có hình vẽ màu trắng là loại biển gì dưới đây??', N'Biển báo hiệu lệnh phải thi hành.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (2,N'Bạn đang lái xe trong khu vực đô thị từ 22 giờ đến 5 giờ sáng hôm sau và cần vượt một xe khác, bạn cần báo hiệu như thế nào để đảm bảo an toàn giao thông?', N'Chỉ được báo hiệu bằng đèn.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (2,N'Người điều khiển phương tiện tham gia giao thông trong hầm đường bộ ngoài việc phải tuân thủ các quy tắc giao thông còn phải thực hiện những quy định nào dưới đây?', N'Xe cơ giới, xe máy chuyên dùng phải bật đèn; xe thô sơ phải bật đèn hoặc có vật phát sáng báo hiệu; chỉ được dừng xe, đỗ xe ở nơi quy định.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (2,N'Trên đoạn đường hai chiều không có giải phân cách giữa, người lái xe không được vượt xe khác trong các trường hợp nào dưới đây?', N'Male');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (2,N'Khi điều khiển xe chạy với tốc độ dưới 60 km/h, để đảm bảo khoảng cách an toàn giữa hai xe, người lái xe phải điều khiển xe như thế nào?', N'Cả ý 1 và ý 2.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (3,N'Để báo hiệu cho xe phía trước biết xe mô tô của bạn muốn vượt, bạn phải có tín hiệu như thế nào dưới đây?', N'Bạn phải có tín hiệu bằng đèn hoặc còi.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (3,N'Khi điều khiển xe mô tô tay ga xuống đường dốc dài, độ dốc cao, người lái xe cần thực hiện các thao tác nào dưới đây để đảm bảo an toàn?', N'Giữ tay ga ở mức độ phù hợp, sử dụng phanh trước và phanh sau để giảm tốc độ.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (3,N'Tay ga trên xe mô tô hai bánh có tác dụng gì trong các trường hợp dưới đây?', N'Cả ý 1 và ý 2.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (3,N'“Làn đường” là gì?', N'Là một phần của phần đường xe chạy được chia theo chiều dọc của đường, có bề rộng đủ cho xe chạy an toàn.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (3,N'“Người tham gia giao thông đường bộ” gồm những đối tượng nào?', N'Cả ý 1 và ý 2.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (4,N'Theo Luật phòng chống tác hại của rượu, bia, đối tượng nào dưới đây bị cấm sử dụng rượu bia khi tham gia giao thông?', N'Người điều khiển: Xe ô tô, xe mô tô, xe đạp, xe gắn máy.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (4,N'Người điều khiển xe mô tô hai bánh, ba bánh, xe gắn máy có được phép sử dụng xe để kéo hoặc đẩy các phương tiện khác khi tham gia giao thông không?', N'Không được phép.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (4,N'Hành vi vận chuyển đồ vật cồng kềnh bằng xe mô tô, xe gắn máy khi tham gia giao thông có được phép hay không?', N'Không được vận chuyển.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (4,N'Biển báo hiệu hình chữ nhật hoặc hình vuông hoặc hình mũi tên nền xanh lam là loại biển gì?', N'Biển báo chỉ dẫn.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (4,N'Khi điều khiển xe chạy trên đường biết có xe sau xin vượt nếu đủ điều kiện an toàn người lái xe phải làm gì?', N'Người điều khiển phương tiện phía trước phải giảm tốc độ, đi sát về bên phải của phần đường xe chạy cho đến khi xe sau đã vượt qua, không được gây trở ngại cho xe sau vượt.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (5,N'Người ngồi trên xe mô tô 2 bánh, xe gắn máy phải đội mũ bảo hiểm có cài quai đúng quy cách khi nào?', N'Khi tham gia giao thông đường bộ.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (5,N'Người lái xe mô tô xử lý như thế nào khi cho xe mô tô phía sau vượt?', N'Nếu đủ điều kiện an toàn, người lái xe phải giảm tốc độ, đi sát về bên phải của phần đường xe chạy cho đến khi xe sau đã vượt qua, không được gây trở ngại đối với xe xin vượt.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (5,N'Người lái xe phải giảm tốc độ thấp hơn tốc độ tối đa cho phép đến mức cần thiết, chú ý quan sát và chuẩn bị sẵn sàng những tình huống có thế xảy ra để phòng ngừa tai nạn trong các trường hợp nào dưới đây?', N'Gặp biển báo nguy hiểm trên đường.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (5,N'Người điều khiển xe mô tô phải giảm tốc độ và hết sức thận trọng khi qua những đoạn đường nào dưới đây?', N'Tất cả các ý nêu trên.');
INSERT INTO Question (QuizSetId, Text, AnswerCorrect) VALUES (5,N'Khi quay đầu xe, người lái xe cần phải quan sát và thực hiện các thao tác nào để đảm bảo an toàn giao thông?', N'Quan sát biển báo hiệu để biết nơi được phép quay đầu; quan sát kỹ địa hình nơi chọn để quay đầu; lựa chọn quỹ đạo quay đầu xe cho thích hợp; quay đầu xe với tốc độ thấp; thường xuyên báo tín hiệu để người, các phương tiện xung quanh được biết; nếu quay đầu xe ở nơi nguy hiểm thì đưa đầu xe về phía nguy hiểm đưa đuôi xe về phía an toàn.');

INSERT INTO Answer (QuestionId, Text) VALUES (1,N'Phần mặt đường và lề đường.');
INSERT INTO Answer (QuestionId, Text) VALUES (1,N'Phần đường xe chạy.');
INSERT INTO Answer (QuestionId, Text) VALUES (1,N'Phần đường xe cơ giới.');
INSERT INTO Answer (QuestionId, Text) VALUES (1,N'Đố biết đấy.');
INSERT INTO Answer (QuestionId, Text) VALUES (2,N'1-Phương tiện giao thông cơ giới đường bộ.');
INSERT INTO Answer (QuestionId, Text) VALUES (2,N'2-Phương tiện giao thông thô sơ đường bộ và xe máy chuyên dùng.');
INSERT INTO Answer (QuestionId, Text) VALUES (2,N'3-Cả 2 đều sai');
INSERT INTO Answer (QuestionId, Text) VALUES (2,N'4-Cả ý 1 và ý 2.');
INSERT INTO Answer (QuestionId, Text) VALUES (3,N'Chỉ bị nhắc nhở.');
INSERT INTO Answer (QuestionId, Text) VALUES (3,N'Bị xử phạt hành chính hoặc có thể bị xử lý hình sự tùy theo mức độ vi phạm.');
INSERT INTO Answer (QuestionId, Text) VALUES (3,N'Không bị xử lý hình sự.');
INSERT INTO Answer (QuestionId, Text) VALUES (3,N'Bị thầy Tiến đấm');
INSERT INTO Answer (QuestionId, Text) VALUES (4,N'Không được vượt.');
INSERT INTO Answer (QuestionId, Text) VALUES (4,N'Được vượt khi đang đi trên cầu.');
INSERT INTO Answer (QuestionId, Text) VALUES (4,N'Được phép vượt khi đi qua nơi giao nhau có ít phương tiện cùng tham gia giao thông.');
INSERT INTO Answer (QuestionId, Text) VALUES (4,N'Được vượt khi đảm bảo an toàn.');
INSERT INTO Answer (QuestionId, Text) VALUES (5,N'Chỉ được kéo nếu đã nhìn thấy trạm xăng.');
INSERT INTO Answer (QuestionId, Text) VALUES (5,N'Chỉ được thực hiện trên đường vắng phương tiện cùng tham gia giao thông.');
INSERT INTO Answer (QuestionId, Text) VALUES (5,N'Không được phép.');
INSERT INTO Answer (QuestionId, Text) VALUES (5,N'Thích thì kéo thôi.');
INSERT INTO Answer (QuestionId, Text) VALUES (6,N'Biển báo nguy hiểm.');
INSERT INTO Answer (QuestionId, Text) VALUES (6,N'Biển báo cấm.');
INSERT INTO Answer (QuestionId, Text) VALUES (6,N'Biển báo hiệu lệnh phải thi hành.');
INSERT INTO Answer (QuestionId, Text) VALUES (6,N'Biển báo chỉ dẫn.');
INSERT INTO Answer (QuestionId, Text) VALUES (7,N'Phải báo hiệu bằng đèn hoặc còi;');
INSERT INTO Answer (QuestionId, Text) VALUES (7,N'Chỉ được báo hiệu bằng còi.');
INSERT INTO Answer (QuestionId, Text) VALUES (7,N'Phải báo hiệu bằng cả còi và đèn.');
INSERT INTO Answer (QuestionId, Text) VALUES (7,N'Chỉ được báo hiệu bằng đèn.');
INSERT INTO Answer (QuestionId, Text) VALUES (8,N'Xe cơ giới, xe máy chuyên dùng phải bật đèn; xe thô sơ phải bật đèn hoặc có vật phát sáng báo hiệu; chỉ được dừng xe, đỗ xe ở nơi quy định.');
INSERT INTO Answer (QuestionId, Text) VALUES (8,N'Xe cơ giới phải bật đèn ngay cả khi đường hầm sáng; phải cho xe chạy trên một làn đường và chỉ chuyển làn ở nơi được phép; được quay đầu xe, lùi xe khi cần thiết.');
INSERT INTO Answer (QuestionId, Text) VALUES (8,N'Xe máy chuyên dùng phải bật đèn ngay cả khi đường hầm sáng; phải cho xe chạy trên một làn đường và chỉ chuyển làn ở nơi được phép; được quay đầu xe, lùi xe khi cần thiết.');
INSERT INTO Answer (QuestionId, Text) VALUES (8,N'Trong hầm đường bộ, nghiêm cấm việc quay đầu và lùi xe.');
INSERT INTO Answer (QuestionId, Text) VALUES (9,N'Xe bị vượt bất ngờ tăng tốc độ và cố tình không nhường đường.');
INSERT INTO Answer (QuestionId, Text) VALUES (9,N'Xe bị vượt giảm tốc độ và nhường đường.');
INSERT INTO Answer (QuestionId, Text) VALUES (9,N'Phát hiện có xe đi ngược chiều.');
INSERT INTO Answer (QuestionId, Text) VALUES (9,N'Cả ý 1 và ý 3.');
INSERT INTO Answer (QuestionId, Text) VALUES (10,N'Chủ động giữ khoảng cách an toàn phù hợp với xe chạy liền trước xe của mình.');
INSERT INTO Answer (QuestionId, Text) VALUES (10,N'Đảm bảo khoảng cách an toàn theo mật độ phương tiện, tình hình giao thông thực tế.');
INSERT INTO Answer (QuestionId, Text) VALUES (10,N'Cả ý 1 và ý 2.');
INSERT INTO Answer (QuestionId, Text) VALUES (10,N'Còn lâu mới nói');
INSERT INTO Answer (QuestionId, Text) VALUES (11,N'Ra tín hiệu bằng tay rồi cho xe vượt qua.');
INSERT INTO Answer (QuestionId, Text) VALUES (11,N'Tăng ga mạnh để gây sự chú ý rồi cho xe vượt qua.');
INSERT INTO Answer (QuestionId, Text) VALUES (11,N'Bạn phải có tín hiệu bằng đèn hoặc còi.');
INSERT INTO Answer (QuestionId, Text) VALUES (11,N'Chửi xe đằng trước');
INSERT INTO Answer (QuestionId, Text) VALUES (12,N'Giữ tay ga ở mức độ phù hợp, sử dụng phanh trước và phanh sau để giảm tốc độ.');
INSERT INTO Answer (QuestionId, Text) VALUES (12,N'Nhả hết tay ga, tắt động cơ, sử dụng phanh trước và phanh sau để giảm tốc độ.');
INSERT INTO Answer (QuestionId, Text) VALUES (12,N'Sử dụng phanh trước để giảm tốc độ kết hợp với tắt chìa khóa điện của xe.');
INSERT INTO Answer (QuestionId, Text) VALUES (12,N'Xuống xe dắt bộ');
INSERT INTO Answer (QuestionId, Text) VALUES (13,N'Để điều khiển xe chạy về phía trước.');
INSERT INTO Answer (QuestionId, Text) VALUES (13,N'Để điều tiết công suất động cơ qua đó điều khiển tốc độ của xe.');
INSERT INTO Answer (QuestionId, Text) VALUES (13,N'Để điều khiển xe chạy lùi.');
INSERT INTO Answer (QuestionId, Text) VALUES (13,N'Cả ý 1 và ý 2.');
INSERT INTO Answer (QuestionId, Text) VALUES (14,N'Là một phần của phần đường xe chạy được chia theo chiều dọc của đường, sử dụng cho xe chạy.');
INSERT INTO Answer (QuestionId, Text) VALUES (14,N'Là một phần của phần đường xe chạy được chia theo chiều dọc của đường, có bề rộng đủ cho xe chạy an toàn.');
INSERT INTO Answer (QuestionId, Text) VALUES (14,N'Là đường cho xe ô tô chạy, dừng, đỗ an toàn.');
INSERT INTO Answer (QuestionId, Text) VALUES (14,N'Đường dành cho người đi bộ');
INSERT INTO Answer (QuestionId, Text) VALUES (15,N'Người điều khiển, người sử dụng phương tiện tham gia giao thông đường bộ.');
INSERT INTO Answer (QuestionId, Text) VALUES (15,N'Người điều khiển, dẫn dắt súc vật; người đi bộ trên đường bộ.');
INSERT INTO Answer (QuestionId, Text) VALUES (15,N'Xe tăng, Tàu hỏa, Phi cơ');
INSERT INTO Answer (QuestionId, Text) VALUES (15,N'Cả ý 1 và ý 2.');
INSERT INTO Answer (QuestionId, Text) VALUES (16,N'Người điều khiển: Xe ô tô, xe mô tô, xe đạp, xe gắn máy.');
INSERT INTO Answer (QuestionId, Text) VALUES (16,N'Người đi bộ.');
INSERT INTO Answer (QuestionId, Text) VALUES (16,N'Cả ý 1 và ý 2.');
INSERT INTO Answer (QuestionId, Text) VALUES (16,N'Người ngồi phía sau người điều khiển xe cơ giới.');
INSERT INTO Answer (QuestionId, Text) VALUES (17,N'Nếu phương tiện được kéo, đẩy có khối lượng nhỏ hơn phương tiện của mình.');
INSERT INTO Answer (QuestionId, Text) VALUES (17,N'Tuỳ trường hợp.');
INSERT INTO Answer (QuestionId, Text) VALUES (17,N'Không được phép.');
INSERT INTO Answer (QuestionId, Text) VALUES (17,N'Được phép');
INSERT INTO Answer (QuestionId, Text) VALUES (18,N'Không được vận chuyển.');
INSERT INTO Answer (QuestionId, Text) VALUES (18,N'Chỉ được vận chuyển khi đã chằng buộc cẩn thận.');
INSERT INTO Answer (QuestionId, Text) VALUES (18,N'Chỉ được vận chuyển vật cồng kềnh trên xe máy nếu khoảng cách về nhà ngắn hơn 2 km.');
INSERT INTO Answer (QuestionId, Text) VALUES (18,N'Kéo lê ra đường');
INSERT INTO Answer (QuestionId, Text) VALUES (19,N'Biển báo nguy hiểm.');
INSERT INTO Answer (QuestionId, Text) VALUES (19,N'Biển báo cấm.');
INSERT INTO Answer (QuestionId, Text) VALUES (19,N'Biển báo hiệu lệnh phải thi hành.');
INSERT INTO Answer (QuestionId, Text) VALUES (19,N'Biển báo chỉ dẫn.');
INSERT INTO Answer (QuestionId, Text) VALUES (20,N'Tăng tốc độ và ra hiệu cho xe sau vượt, không được gây trở ngại cho xe sau vượt.');
INSERT INTO Answer (QuestionId, Text) VALUES (20,N'Người điều khiển phương tiện phía trước phải giảm tốc độ, đi sát về bên phải của phần đường xe chạy cho đến khi xe sau đã vượt qua, không được gây trở ngại cho xe sau vượt.');
INSERT INTO Answer (QuestionId, Text) VALUES (20,N'Cho xe tránh về bên trái mình và ra hiệu cho xe sau vượt; nếu có chướng ngại vật phía trước hoặc thiếu điều kiện an toàn chưa cho vượt được phải ra hiệu cho xe sau biết; cấm gây trở ngại cho xe xin vượt.');
INSERT INTO Answer (QuestionId, Text) VALUES (20,N'Tạt đầu xe đấy đánh võng trước mặt');
INSERT INTO Answer (QuestionId, Text) VALUES (21,N'Khi tham gia giao thông đường bộ.');
INSERT INTO Answer (QuestionId, Text) VALUES (21,N'Chỉ khi đi trên đường chuyên dùng; đường cao tốc.');
INSERT INTO Answer (QuestionId, Text) VALUES (21,N'Khi tham gia giao thông trên đường tỉnh lộ hoặc quốc lộ.');
INSERT INTO Answer (QuestionId, Text) VALUES (21,N'Khi đánh võng');
INSERT INTO Answer (QuestionId, Text) VALUES (22,N'Male');
INSERT INTO Answer (QuestionId, Text) VALUES (22,N'Lái xe vào lề đường bên trái và giảm tốc độ để xe phía sau vượt qua, không được gây trở ngại đối với xe xin vượt.');
INSERT INTO Answer (QuestionId, Text) VALUES (22,N'Nếu đủ điều kiện an toàn, người lái xe phải tăng tốc độ, đi sát về bên phải của phần đường xe chạy cho đến khi xe sau đã vượt qua.');
INSERT INTO Answer (QuestionId, Text) VALUES (22,N'Không cho vượt, tạt đầu');
INSERT INTO Answer (QuestionId, Text) VALUES (23,N'Gặp biển báo nguy hiểm trên đường.');
INSERT INTO Answer (QuestionId, Text) VALUES (23,N'Gặp biển chỉ dẫn trên đường.');
INSERT INTO Answer (QuestionId, Text) VALUES (23,N'Gặp biển báo hết mọi lệnh cấm.');
INSERT INTO Answer (QuestionId, Text) VALUES (23,N'Gặp biển báo hết hạn chế tốc độ tối đa cho phép.');
INSERT INTO Answer (QuestionId, Text) VALUES (24,N'Đường ướt, đường có sỏi cát trên nền đường.');
INSERT INTO Answer (QuestionId, Text) VALUES (24,N'Đường hẹp có nhiều điểm giao cắt từ hai phía.');
INSERT INTO Answer (QuestionId, Text) VALUES (24,N'Đường đèo dốc, vòng liên tục.');
INSERT INTO Answer (QuestionId, Text) VALUES (24,N'Tất cả các ý nêu trên.');
INSERT INTO Answer (QuestionId, Text) VALUES (25,N'Quan sát biển báo hiệu để biết nơi được phép quay đầu; quan sát kỹ địa hình nơi chọn để quay đầu; lựa chọn quỹ đạo quay đầu xe cho thích hợp; quay đầu xe với tốc độ thấp; thường xuyên báo tín hiệu để người, các phương tiện xung quanh được biết; nếu quay đầu xe ở nơi nguy hiểm thì đưa đầu xe về phía nguy hiểm đưa đuôi xe về phía an toàn.');
INSERT INTO Answer (QuestionId, Text) VALUES (25,N'Quan sát biển báo hiệu để biết nơi được phép quay đầu; quan sát kỹ địa hình nơi chọn để quay đầu; lựa chọn quỹ đạo quay đầu xe; quay đầu xe với tốc độ tối đa; thường xuyên báo tín hiệu để người, các phương tiện xung quanh được biết; nếu quay đầu xe ở nơi nguy hiểm thì đưa đuôi xe về phía nguy hiểm và đầu xe về phía an toàn.');
INSERT INTO Answer (QuestionId, Text) VALUES (25,N'Thích thì quay đầu');
INSERT INTO Answer (QuestionId, Text) VALUES (25,N'Cứ quay để xa sau tự tránh');