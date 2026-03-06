<template>
  <AForm ref="formRef" :model="formState" layout="vertical">
    <AFormItem
      label="table_meta URL"
      name="table_meta"
      :rules="[
        { required: true, message: '请输入 table_meta URL' },
        { type: 'url', message: '请输入正确的 URL 地址' },
      ]"
    >
      <template #extra>
        <span>参考</span>
        <a
          href="https://feishu.feishu.cn/docx/GwBXdq7cmoZahfx8faQchcS2nXf#VvEvdbk9wo7DSvxSMSEceTzGncb"
          target="_blank"
          >飞书表结构接口</a
        >
      </template>
      <AInput v-model:value="formState.table_meta" placeholder="请输入返回 table_meta 的接口地址" />
    </AFormItem>

    <AFormItem
      label="table_record URL"
      name="table_record"
      :rules="[
        { required: true, message: '请输入 table_record URL' },
        { type: 'url', message: '请输入正确的 URL 地址' },
      ]"
    >
      <template #extra>
        <span>参考</span>
        <a
          href="https://feishu.feishu.cn/docx/GwBXdq7cmoZahfx8faQchcS2nXf#KyMxdV036o6XXqx68HwcNyomnDh"
          target="_blank"
          >飞书表记录接口</a
        >
      </template>
      <AInput
        v-model:value="formState.table_record"
        placeholder="请输入返回 table_record 的接口地址"
      />
    </AFormItem>

    <AFormItem style="text-align: right">
      <AButton @click="handleReset">重置</AButton>
      &nbsp;
      <AButton type="primary" :loading="loading" @click="handleSubmit">下一步</AButton>
    </AFormItem>
  </AForm>
</template>

<script lang="ts" setup>
import {
  Button as AButton,
  Form as AForm,
  FormItem as AFormItem,
  Input as AInput,
  type FormInstance,
} from 'ant-design-vue';

import { bitable } from '@lark-base-open/connector-api';
import { onMounted, ref, toRaw, unref } from 'vue';

const loading = ref(false);
const formRef = ref<FormInstance>();
const formState = ref<Record<string, any>>({});

const handleReset = () => {
  formRef.value?.resetFields();
};

const handleSubmit = () => {
  loading.value = true;
  formRef.value
    ?.validate()
    .then(() => {
      const config = toRaw(unref(formState));
      bitable.saveConfigAndGoNext(config);
    })
    .finally(() => {
      loading.value = false;
    });
};

onMounted(async () => {
  formState.value = await bitable.getConfig();
});
</script>
