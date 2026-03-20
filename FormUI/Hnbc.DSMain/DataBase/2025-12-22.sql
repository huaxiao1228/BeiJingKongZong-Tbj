USE nanshan;
-- 为 tbj_devmatchsetting 表添加 RotateAngle 字段
ALTER TABLE tbj_devmatchsetting 
ADD COLUMN RotateAngle INT DEFAULT 0 COMMENT '旋转角度';

ALTER TABLE tbj_devmatchsetting 
ADD COLUMN BrightnessValue INT DEFAULT 0 COMMENT '视觉处理亮度值';

ALTER TABLE tbj_devmatchsetting 
ADD COLUMN ZoomValue DOUBLE(3,2) DEFAULT 1.00 COMMENT '缩放值';

ALTER TABLE tbj_devmatchsetting 
ADD COLUMN CutLeft INT DEFAULT 0 COMMENT '裁剪左侧值';

ALTER TABLE tbj_devmatchsetting 
ADD COLUMN CutRight INT DEFAULT 0 COMMENT '裁剪右侧值';

ALTER TABLE tbj_devmatchsetting 
ADD COLUMN CutUp INT DEFAULT 0 COMMENT '裁剪上侧值';

ALTER TABLE tbj_devmatchsetting 
ADD COLUMN CutDown INT DEFAULT 0 COMMENT '裁剪下侧值';

SELECT * FROM tbj_devmatchsetting;