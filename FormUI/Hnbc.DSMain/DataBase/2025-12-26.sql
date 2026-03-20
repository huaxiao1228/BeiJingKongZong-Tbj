
USE nanshan;

-- MySQL中修改默认值
ALTER TABLE tbj_devmatchsetting 
MODIFY COLUMN PrintingLeft VARCHAR(36) DEFAULT '71' COMMENT '宽度设置';

ALTER TABLE tbj_devmatchsetting 
MODIFY COLUMN PrintingRight VARCHAR(36) DEFAULT '1' COMMENT '偏移量';

-- 修改
UPDATE tbj_devmatchsetting SET PrintingLeft = 71 WHERE PrintingLeft < 71;
UPDATE tbj_devmatchsetting SET PrintingLeft = 160 WHERE PrintingLeft > 160;

SELECT * FROM tbj_devmatchsetting;